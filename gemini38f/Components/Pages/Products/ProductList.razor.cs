using BlazorEfCoreTutorial.Domain.Enums;
using BlazorEfCoreTutorial.Services.DTOs;
using BlazorEfCoreTutorial.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace BlazorEfCoreTutorial.Components.Pages.Products;

public partial class ProductList : ComponentBase
{
    [Inject] private IProductService ProductService { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;

    private MudDataGrid<ProductDto>? _grid;
    private string? _searchTerm;
    private string? _selectedCategory;
    private int? _selectedStatus;
    private IReadOnlyList<string> _categories = [];

    protected override async Task OnInitializedAsync()
    {
        await LoadCategoriesAsync();
    }

    private async Task LoadCategoriesAsync()
    {
        try
        {
            _categories = await ProductService.GetCategoriesAsync();
        }
        catch (Exception ex)
        {
            Snackbar.Add($"카테고리 목록 조회 실패: {ex.Message}", Severity.Error);
        }
    }

    private async Task<GridData<ProductDto>> ServerReload(GridState<ProductDto> state, CancellationToken cancellationToken)
    {
        var sortDefinition = state.SortDefinitions.FirstOrDefault();
        var request = new GridDataRequest
        {
            PageIndex = state.Page,
            PageSize = state.PageSize,
            SortLabel = sortDefinition?.SortBy,
            SortDescending = sortDefinition?.Descending ?? false,
            SearchTerm = _searchTerm,
            Category = _selectedCategory,
            Status = _selectedStatus
        };

        try
        {
            var result = await ProductService.GetProductsAsync(request, cancellationToken);
            return new GridData<ProductDto>
            {
                TotalItems = result.TotalCount,
                Items = result.Items
            };
        }
        catch (Exception ex)
        {
            Snackbar.Add($"상품 데이터 로딩 중 오류: {ex.Message}", Severity.Error);
            return new GridData<ProductDto>
            {
                TotalItems = 0,
                Items = []
            };
        }
    }

    private async Task ApplyFilterAsync()
    {
        if (_grid != null)
        {
            await _grid.ReloadServerData();
        }
    }

    private async Task ResetFilterAsync()
    {
        _searchTerm = null;
        _selectedCategory = null;
        _selectedStatus = null;
        if (_grid != null)
        {
            await _grid.ReloadServerData();
        }
    }

    private async Task OnSearchKeyUp(KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
        {
            await ApplyFilterAsync();
        }
    }

    private async Task OnSearchClear()
    {
        _searchTerm = null;
        await ApplyFilterAsync();
    }

    private async Task OpenCreateDialogAsync()
    {
        var parameters = new DialogParameters<ProductDialog>
        {
            { x => x.IsEditMode, false },
            { x => x.Model, new ProductCreateUpdateDto() }
        };

        var options = new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true, CloseButton = true };
        var dialog = await DialogService.ShowAsync<ProductDialog>("신규 상품 등록", parameters, options);
        var result = await dialog.Result;

        if (result != null && !result.Canceled && _grid != null)
        {
            await LoadCategoriesAsync();
            await _grid.ReloadServerData();
        }
    }

    private async Task OpenEditDialogAsync(ProductDto item)
    {
        var updateModel = new ProductCreateUpdateDto
        {
            Code = item.Code,
            Name = item.Name,
            Category = item.Category,
            Price = item.Price,
            StockQuantity = item.StockQuantity,
            Status = item.Status,
            SupplierContactPerson = item.SupplierContactPerson,
            SupplierEmail = item.SupplierEmail,
            SupplierPhone = item.SupplierPhone,
            Manufacturer = item.Manufacturer,
            ModelName = item.ModelName,
            WarrantyMonths = item.WarrantyMonths,
            TagsInput = string.Join(", ", item.Tags)
        };

        var parameters = new DialogParameters<ProductDialog>
        {
            { x => x.IsEditMode, true },
            { x => x.ProductId, item.Id },
            { x => x.Model, updateModel },
            { x => x.RowVersion, item.RowVersion }
        };

        var options = new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true, CloseButton = true };
        var dialog = await DialogService.ShowAsync<ProductDialog>("상품 정보 수정", parameters, options);
        var result = await dialog.Result;

        if (result != null && !result.Canceled && _grid != null)
        {
            await LoadCategoriesAsync();
            await _grid.ReloadServerData();
        }
    }

    private async Task DeleteProductAsync(ProductDto item)
    {
        var confirmed = await DialogService.ShowMessageBoxAsync(
            "상품 삭제 확인",
            $"정말 '{item.Name}' 상품을 삭제하시겠습니까?",
            yesText: "삭제",
            cancelText: "취소");

        if (confirmed == true)
        {
            try
            {
                var success = await ProductService.DeleteProductAsync(item.Id);
                if (success)
                {
                    Snackbar.Add($"'{item.Name}' 상품이 삭제되었습니다.", Severity.Success);
                    if (_grid != null)
                    {
                        await _grid.ReloadServerData();
                    }
                }
            }
            catch (Exception ex)
            {
                Snackbar.Add(ex.Message, Severity.Error);
            }
        }
    }

    private static Color GetStatusColor(ProductStatus status) => status switch
    {
        ProductStatus.Sale => Color.Success,
        ProductStatus.SoldOut => Color.Warning,
        ProductStatus.Suspended => Color.Dark,
        _ => Color.Default
    };

    private static string GetStatusText(ProductStatus status) => status switch
    {
        ProductStatus.Sale => "판매중",
        ProductStatus.SoldOut => "품절",
        ProductStatus.Suspended => "판매중지",
        _ => status.ToString()
    };
}
