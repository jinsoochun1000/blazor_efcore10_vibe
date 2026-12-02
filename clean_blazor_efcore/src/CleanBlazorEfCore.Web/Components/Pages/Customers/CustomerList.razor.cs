using CleanBlazorEfCore.Application.DTOs.Customers;
using CleanBlazorEfCore.Application.Interfaces;
using CleanBlazorEfCore.Web.Components.Dialogs;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace CleanBlazorEfCore.Web.Components.Pages.Customers;

public partial class CustomerList : ComponentBase
{
    [Inject]
    private ICustomerService CustomerService { get; set; } = null!;

    [Inject]
    private IDialogService DialogService { get; set; } = null!;

    [Inject]
    private ISnackbar Snackbar { get; set; } = null!;

    private MudDataGrid<CustomerDto> _dataGrid = null!;
    private readonly CustomerFilterDto _filter = new();
    private HashSet<CustomerDto> _selectedCustomers = [];

    /// <summary>
    /// MudDataGrid ServerData 비동기 로딩 대리자 (EF Core 10 서버 사이드 페이징/정렬)
    /// </summary>
    private async Task<GridData<CustomerDto>> LoadServerData(GridState<CustomerDto> state, CancellationToken cancellationToken = default)
    {
        _filter.PageIndex = state.Page;
        _filter.PageSize = state.PageSize;

        var sortDef = state.SortDefinitions.FirstOrDefault();
        if (sortDef != null)
        {
            _filter.SortBy = sortDef.SortBy;
            _filter.SortDescending = sortDef.Descending;
        }
        else
        {
            _filter.SortBy = null;
            _filter.SortDescending = false;
        }

        try
        {
            var pagedResult = await CustomerService.GetPagedCustomersAsync(_filter, cancellationToken);

            return new GridData<CustomerDto>
            {
                TotalItems = pagedResult.TotalCount,
                Items = pagedResult.Items
            };
        }
        catch (Exception ex)
        {
            Snackbar.Add($"고객 목록을 불러오는 중 오류가 발생했습니다: {ex.Message}", Severity.Error);
            return new GridData<CustomerDto> { TotalItems = 0, Items = [] };
        }
    }

    /// <summary>
    /// 조회 (검색)
    /// </summary>
    private async Task ReloadGrid()
    {
        _selectedCustomers.Clear();
        await _dataGrid.ReloadServerData();
    }

    /// <summary>
    /// 필터 조건 초기화
    /// </summary>
    private async Task ResetFilter()
    {
        _filter.SearchText = string.Empty;
        _selectedCustomers.Clear();
        await _dataGrid.ReloadServerData();
    }

    /// <summary>
    /// 검색창 Enter 키 입력 처리
    /// </summary>
    private async Task OnSearchKeyUp(KeyboardEventArgs e)
    {
        if (e.Key is "Enter" or "NumpadEnter")
        {
            await ReloadGrid();
        }
    }

    /// <summary>
    /// 신규 고객 등록 다이얼로그 호출
    /// </summary>
    private async Task OpenCreateDialog()
    {
        var options = new DialogOptions
        {
            CloseOnEscapeKey = true,
            MaxWidth = MaxWidth.Small,
            FullWidth = true
        };

        var dialog = await DialogService.ShowAsync<CustomerDialog>("신규 고객 등록", options);
        var result = await dialog.Result;

        if (result != null && !result.Canceled)
        {
            await _dataGrid.ReloadServerData();
        }
    }

    /// <summary>
    /// 고객 정보 수정 다이얼로그 호출
    /// </summary>
    private async Task OpenEditDialog(CustomerDto customer)
    {
        var parameters = new DialogParameters<CustomerDialog>
        {
            { x => x.Customer, customer }
        };

        var options = new DialogOptions
        {
            CloseOnEscapeKey = true,
            MaxWidth = MaxWidth.Small,
            FullWidth = true
        };

        var dialog = await DialogService.ShowAsync<CustomerDialog>("고객 정보 수정", parameters, options);
        var result = await dialog.Result;

        if (result != null && !result.Canceled)
        {
            await _dataGrid.ReloadServerData();
        }
    }

    /// <summary>
    /// 고객 단건 삭제 (EF Core 10 ExecuteDeleteAsync)
    /// </summary>
    private async Task DeleteSingle(CustomerDto customer)
    {
        var confirmed = await DialogService.ShowMessageBoxAsync(
            "고객 삭제 확인",
            $"고객 [{customer.CustNm} ({customer.CustId})]을(를) 정말 삭제하시겠습니까?",
            yesText: "삭제",
            cancelText: "취소");

        if (confirmed != true) return;

        try
        {
            var success = await CustomerService.DeleteCustomerAsync(customer.CustId);
            if (success)
            {
                Snackbar.Add($"고객 [{customer.CustNm}]이(가) 삭제되었습니다.", Severity.Success);
                _selectedCustomers.Remove(customer);
                await _dataGrid.ReloadServerData();
            }
            else
            {
                Snackbar.Add("삭제할 고객을 찾을 수 없습니다.", Severity.Warning);
            }
        }
        catch (Exception ex)
        {
            Snackbar.Add($"삭제 중 오류가 발생했습니다: {ex.Message}", Severity.Error);
        }
    }

    /// <summary>
    /// 다중 선택 고객 일괄 삭제 (EF Core 10 ExecuteDeleteAsync)
    /// </summary>
    private async Task BulkDelete()
    {
        if (_selectedCustomers.Count == 0) return;

        var count = _selectedCustomers.Count;
        var confirmed = await DialogService.ShowMessageBoxAsync(
            "선택 일괄 삭제 확인",
            $"선택한 {count}명의 고객을 모두 삭제하시겠습니까?\nEF Core 10 ExecuteDeleteAsync로 일괄 삭제 처리됩니다.",
            yesText: "일괄 삭제",
            cancelText: "취소");

        if (confirmed != true) return;

        try
        {
            var ids = _selectedCustomers.Select(c => c.CustId).ToList();
            var affected = await CustomerService.BulkDeleteCustomersAsync(ids);

            Snackbar.Add($"총 {affected}명의 고객이 성공적으로 삭제되었습니다.", Severity.Success);
            _selectedCustomers.Clear();
            await _dataGrid.ReloadServerData();
        }
        catch (Exception ex)
        {
            Snackbar.Add($"일괄 삭제 중 오류가 발생했습니다: {ex.Message}", Severity.Error);
        }
    }
}
