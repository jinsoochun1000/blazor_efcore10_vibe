using BlazorEfCoreTutorial.Domain.Enums;
using BlazorEfCoreTutorial.Services.DTOs;
using BlazorEfCoreTutorial.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorEfCoreTutorial.Components.Pages.EfCoreLab;

public partial class EfCoreLab : ComponentBase
{
    [Inject] private IEfCoreFeatureService EfCoreFeatureService { get; set; } = default!;
    [Inject] private IProductService ProductService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;

    // 1. Bulk Update State
    private string _bulkCategory = "주변기기";
    private decimal _discountPercent = 10m;
    private bool _isExecutingBulkUpdate;
    private BulkOperationResult? _bulkUpdateResult;
    private IReadOnlyList<string> _categories = [];

    // 2. Bulk Delete State
    private bool _isExecutingBulkDelete;
    private BulkOperationResult? _bulkDeleteResult;

    // 3. JSON Query State
    private string _jsonSearchTag = "AI가속기";
    private int _minWarranty = 24;
    private IReadOnlyList<ProductDto> _jsonQueryResults = [];

    // 4. Concurrency Simulation State
    private IReadOnlyList<ProductDto> _testProducts = [];
    private long _selectedProductForConcurrency;
    private bool _isSimulatingConflict;
    private string? _concurrencySimulationReport;

    protected override async Task OnInitializedAsync()
    {
        await LoadInitialDataAsync();
    }

    private async Task LoadInitialDataAsync()
    {
        try
        {
            _categories = await ProductService.GetCategoriesAsync();
            if (_categories.Count > 0)
            {
                _bulkCategory = _categories[0];
            }

            var paged = await ProductService.GetProductsAsync(new GridDataRequest { PageIndex = 0, PageSize = 30 });
            _testProducts = paged.Items;
            if (_testProducts.Count > 0)
            {
                _selectedProductForConcurrency = _testProducts[0].Id;
            }

            // 초기 JSON 검색 1회 실행
            await SearchByJsonAsync();
        }
        catch (Exception ex)
        {
            Snackbar.Add($"데이터 로딩 오류: {ex.Message}", Severity.Error);
        }
    }

    private async Task ExecuteBulkPriceUpdateAsync()
    {
        if (string.IsNullOrWhiteSpace(_bulkCategory))
        {
            Snackbar.Add("카테고리를 선택해주세요.", Severity.Warning);
            return;
        }

        _isExecutingBulkUpdate = true;
        try
        {
            _bulkUpdateResult = await EfCoreFeatureService.BulkUpdatePriceByCategoryAsync(_bulkCategory, _discountPercent);
            Snackbar.Add(_bulkUpdateResult.Message, Severity.Success);
        }
        catch (Exception ex)
        {
            Snackbar.Add($"일괄 업데이트 실패: {ex.Message}", Severity.Error);
        }
        finally
        {
            _isExecutingBulkUpdate = false;
        }
    }

    private async Task ExecuteBulkDeleteAsync()
    {
        _isExecutingBulkDelete = true;
        try
        {
            _bulkDeleteResult = await EfCoreFeatureService.BulkDeleteSuspendedProductsAsync();
            Snackbar.Add(_bulkDeleteResult.Message, Severity.Info);
        }
        catch (Exception ex)
        {
            Snackbar.Add($"일괄 삭제 실패: {ex.Message}", Severity.Error);
        }
        finally
        {
            _isExecutingBulkDelete = false;
        }
    }

    private async Task SearchByJsonAsync()
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(_jsonSearchTag))
            {
                _jsonQueryResults = await EfCoreFeatureService.SearchProductsByJsonTagAsync(_jsonSearchTag.Trim());
            }
            else
            {
                _jsonQueryResults = await EfCoreFeatureService.SearchProductsByJsonWarrantyAsync(_minWarranty);
            }
        }
        catch (Exception ex)
        {
            Snackbar.Add($"JSON 질의 실패: {ex.Message}", Severity.Error);
        }
    }

    private async Task SimulateConflictAsync()
    {
        if (_selectedProductForConcurrency == 0) return;

        _isSimulatingConflict = true;
        try
        {
            _concurrencySimulationReport = await EfCoreFeatureService.SimulateConcurrencyConflictAsync(_selectedProductForConcurrency);
            Snackbar.Add("동시성 충돌 테스트가 완료되었습니다.", Severity.Success);

            // 상품 목록 상태 갱신
            var paged = await ProductService.GetProductsAsync(new GridDataRequest { PageIndex = 0, PageSize = 30 });
            _testProducts = paged.Items;
        }
        catch (Exception ex)
        {
            Snackbar.Add($"시뮬레이션 중 오류: {ex.Message}", Severity.Error);
        }
        finally
        {
            _isSimulatingConflict = false;
        }
    }
}
