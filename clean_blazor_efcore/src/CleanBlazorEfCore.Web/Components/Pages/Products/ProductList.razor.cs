using CleanBlazorEfCore.Application.DTOs.Categories;
using CleanBlazorEfCore.Application.DTOs.Products;
using CleanBlazorEfCore.Application.Interfaces;
using CleanBlazorEfCore.Domain.Enums;
using CleanBlazorEfCore.Web.Components.Dialogs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace CleanBlazorEfCore.Web.Components.Pages.Products;

public partial class ProductList : ComponentBase
{
    [Inject]
    private IProductService ProductService { get; set; } = default!;

    [Inject]
    private ICategoryService CategoryService { get; set; } = default!;

    [Inject]
    private IDialogService DialogService { get; set; } = default!;

    [Inject]
    private ISnackbar Snackbar { get; set; } = default!;

    private MudDataGrid<ProductDto> _dataGrid = default!;
    private readonly ProductFilterDto _filter = new();
    private IReadOnlyList<CategoryOptionDto> _categories = [];
    private HashSet<ProductDto> _selectedProducts = [];

    protected override async Task OnInitializedAsync()
    {
        _categories = await CategoryService.GetCategoryOptionsAsync();
    }

    /// <summary>
    /// MudDataGrid ServerData 콜백: EF Core 10 서버사이드 페이징, 동적 정렬, 필터 연동
    /// </summary>
    private async Task<GridData<ProductDto>> LoadServerData(GridState<ProductDto> state, CancellationToken cancellationToken = default)
    {
        _filter.PageIndex = state.Page;
        _filter.PageSize = state.PageSize;

        // 정렬 정의 추출
        var sortDefinition = state.SortDefinitions.FirstOrDefault();
        if (sortDefinition != null)
        {
            _filter.SortBy = sortDefinition.SortBy;
            _filter.SortDescending = sortDefinition.Descending;
        }
        else
        {
            _filter.SortBy = "id";
            _filter.SortDescending = false;
        }

        var result = await ProductService.GetPagedProductsAsync(_filter, cancellationToken);

        return new GridData<ProductDto>
        {
            TotalItems = result.TotalCount,
            Items = result.Items
        };
    }

    private async Task ReloadGrid()
    {
        _selectedProducts.Clear();
        if (_dataGrid != null)
        {
            await _dataGrid.ReloadServerData();
        }
    }

    private async Task OnSearchKeyUp(KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
        {
            await ReloadGrid();
        }
    }

    private async Task ResetFilter()
    {
        _filter.SearchText = null;
        _filter.CategoryId = null;
        _filter.Status = null;
        await ReloadGrid();
    }

    private Color GetStatusColor(ProductStatus status) => status switch
    {
        ProductStatus.Active => Color.Success,
        ProductStatus.OutOfStock => Color.Warning,
        ProductStatus.Discontinued => Color.Dark,
        _ => Color.Default
    };

    private async Task OpenCreateDialog()
    {
        var defaultCatId = _categories.FirstOrDefault()?.Id ?? 0;
        var parameters = new DialogParameters<ProductDialog>
        {
            { x => x.IsEditMode, false },
            { x => x.Model, new ProductUpdateDto { CategoryId = defaultCatId, Status = ProductStatus.Active, StockQuantity = 1 } },
            { x => x.CategoryOptions, _categories }
        };

        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small, FullWidth = true };
        var dialog = await DialogService.ShowAsync<ProductDialog>("신규 상품 등록", parameters, options);
        var result = await dialog.Result;

        if (result != null && !result.Canceled)
        {
            await ReloadGrid();
        }
    }

    private async Task OpenEditDialog(ProductDto item)
    {
        var updateDto = new ProductUpdateDto
        {
            Id = item.Id,
            Sku = item.Sku,
            Name = item.Name,
            Description = item.Description,
            UnitPrice = item.UnitPrice,
            CostPrice = item.CostPrice,
            DiscountRate = item.DiscountRate,
            StockQuantity = item.StockQuantity,
            Status = item.Status,
            CategoryId = item.CategoryId,
            RowVersion = item.RowVersion
        };

        var parameters = new DialogParameters<ProductDialog>
        {
            { x => x.IsEditMode, true },
            { x => x.Model, updateDto },
            { x => x.CategoryOptions, _categories }
        };

        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small, FullWidth = true };
        var dialog = await DialogService.ShowAsync<ProductDialog>("상품 정보 수정", parameters, options);
        var result = await dialog.Result;

        if (result != null && !result.Canceled)
        {
            await ReloadGrid();
        }
    }

    private async Task DeleteSingle(ProductDto item)
    {
        var confirmed = await DialogService.ShowMessageBoxAsync(
            "상품 삭제 확인",
            $"정말로 '{item.Name}' ({item.Sku}) 상품을 삭제하시겠습니까?\n이 작업은 EF Core 10 ExecuteDeleteAsync를 통해 즉시 반영됩니다.",
            yesText: "삭제",
            cancelText: "취소");

        if (confirmed == true)
        {
            try
            {
                var success = await ProductService.DeleteProductAsync(item.Id);
                if (success)
                {
                    Snackbar.Add("상품이 성공적으로 삭제되었습니다.", Severity.Success);
                    await ReloadGrid();
                }
                else
                {
                    Snackbar.Add("삭제할 상품을 찾을 수 없습니다.", Severity.Warning);
                }
            }
            catch (Exception ex)
            {
                Snackbar.Add($"삭제 실패: {ex.Message}", Severity.Error);
            }
        }
    }

    private async Task BulkSetOutOfStock()
    {
        if (_selectedProducts.Count == 0) return;

        var ids = _selectedProducts.Select(p => p.Id).ToList();
        var confirmed = await DialogService.ShowMessageBoxAsync(
            "일괄 품절 처리",
            $"선택한 {ids.Count}개 상품을 일괄 '품절' 상태로 변경하시겠습니까?\n(EF Core 10 ExecuteUpdateAsync 직접 쿼리 실행)",
            yesText: "변경 실행",
            cancelText: "취소");

        if (confirmed == true)
        {
            try
            {
                var updated = await ProductService.BulkUpdateStatusAsync(ids, ProductStatus.OutOfStock);
                Snackbar.Add($"{updated}건의 상품이 품절 처리되었습니다. (ExecuteUpdateAsync)", Severity.Success);
                await ReloadGrid();
            }
            catch (Exception ex)
            {
                Snackbar.Add($"일괄 변경 중 오류: {ex.Message}", Severity.Error);
            }
        }
    }

    private async Task BulkDelete()
    {
        if (_selectedProducts.Count == 0) return;

        var ids = _selectedProducts.Select(p => p.Id).ToList();
        var confirmed = await DialogService.ShowMessageBoxAsync(
            "일괄 삭제 확인",
            $"선택한 {ids.Count}개 상품을 영구 삭제하시겠습니까?\n이 작업은 되돌릴 수 없습니다. (EF Core 10 ExecuteDeleteAsync)",
            yesText: "일괄 삭제",
            cancelText: "취소");

        if (confirmed == true)
        {
            try
            {
                var deleted = await ProductService.BulkDeleteProductsAsync(ids);
                Snackbar.Add($"{deleted}건의 상품이 일괄 삭제되었습니다. (ExecuteDeleteAsync)", Severity.Success);
                await ReloadGrid();
            }
            catch (Exception ex)
            {
                Snackbar.Add($"일괄 삭제 실패: {ex.Message}", Severity.Error);
            }
        }
    }
}
