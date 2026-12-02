using BlazorEfCoreTutorial.Domain.Enums;
using BlazorEfCoreTutorial.Services.DTOs;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorEfCoreTutorial.Components.Pages.Orders;

public partial class OrderDetailDialog : ComponentBase
{
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;
    [Parameter] public OrderDto Order { get; set; } = new();

    private void Close() => MudDialog.Close();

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
