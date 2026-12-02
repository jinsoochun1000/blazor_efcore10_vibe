using BlazorEfCoreTutorial.Domain.Enums;
using BlazorEfCoreTutorial.Services.DTOs;
using BlazorEfCoreTutorial.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace BlazorEfCoreTutorial.Components.Pages.Orders;

public partial class OrderList : ComponentBase
{
    [Inject] private IOrderService OrderService { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;

    private MudDataGrid<OrderDto>? _grid;
    private string? _searchTerm;
    private int? _selectedStatus;

    private async Task<GridData<OrderDto>> ServerReload(GridState<OrderDto> state, CancellationToken cancellationToken)
    {
        var sortDefinition = state.SortDefinitions.FirstOrDefault();
        var request = new GridDataRequest
        {
            PageIndex = state.Page,
            PageSize = state.PageSize,
            SortLabel = sortDefinition?.SortBy,
            SortDescending = sortDefinition?.Descending ?? false,
            SearchTerm = _searchTerm,
            Status = _selectedStatus
        };

        try
        {
            var result = await OrderService.GetOrdersAsync(request, cancellationToken);
            return new GridData<OrderDto>
            {
                TotalItems = result.TotalCount,
                Items = result.Items
            };
        }
        catch (Exception ex)
        {
            Snackbar.Add($"주문 데이터 로딩 오류: {ex.Message}", Severity.Error);
            return new GridData<OrderDto>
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
        var options = new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true, CloseButton = true };
        var dialog = await DialogService.ShowAsync<OrderCreateDialog>("신규 주문 접수", options);
        var result = await dialog.Result;

        if (result != null && !result.Canceled && _grid != null)
        {
            await _grid.ReloadServerData();
        }
    }

    private async Task ViewOrderDetailAsync(OrderDto item)
    {
        var parameters = new DialogParameters<OrderDetailDialog>
        {
            { x => x.Order, item }
        };

        var options = new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true, CloseButton = true };
        await DialogService.ShowAsync<OrderDetailDialog>("주문 상세 조회", parameters, options);
    }

    private async Task ChangeStatusAsync(long orderId, OrderStatus newStatus)
    {
        try
        {
            var success = await OrderService.UpdateOrderStatusAsync(orderId, newStatus);
            if (success)
            {
                Snackbar.Add($"주문 상태가 '{GetStatusText(newStatus)}'(으)로 변경되었습니다.", Severity.Success);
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

    private async Task CancelOrderAsync(OrderDto order)
    {
        var confirmed = await DialogService.ShowMessageBoxAsync(
            "주문 취소 및 재고 원복",
            $"주문번호 '{order.OrderNumber}'를 취소하고 포함된 상품들의 재고를 원복하시겠습니까?",
            yesText: "주문 취소",
            cancelText: "닫기");

        if (confirmed == true)
        {
            try
            {
                var success = await OrderService.CancelOrderAsync(order.Id);
                if (success)
                {
                    Snackbar.Add($"주문 '{order.OrderNumber}'가 성공적으로 취소되고 재고가 복구되었습니다.", Severity.Warning);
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

    private static Color GetStatusColor(OrderStatus status) => status switch
    {
        OrderStatus.Pending => Color.Warning,
        OrderStatus.Paid => Color.Info,
        OrderStatus.Shipped => Color.Primary,
        OrderStatus.Delivered => Color.Success,
        OrderStatus.Cancelled => Color.Error,
        _ => Color.Default
    };

    private static string GetStatusText(OrderStatus status) => status switch
    {
        OrderStatus.Pending => "주문접수",
        OrderStatus.Paid => "결제완료",
        OrderStatus.Shipped => "배송중",
        OrderStatus.Delivered => "배송완료",
        OrderStatus.Cancelled => "주문취소",
        _ => status.ToString()
    };
}
