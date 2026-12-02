using BlazorEfCoreTutorial.Domain.Enums;
using BlazorEfCoreTutorial.Services.DTOs;

namespace BlazorEfCoreTutorial.Services.Interfaces;

public interface IOrderService
{
    Task<PagedResult<OrderDto>> GetOrdersAsync(GridDataRequest request, CancellationToken ct = default);
    Task<OrderDto?> GetOrderByIdAsync(long id, CancellationToken ct = default);
    Task<OrderDto> CreateOrderAsync(OrderCreateDto dto, CancellationToken ct = default);
    Task<bool> UpdateOrderStatusAsync(long id, OrderStatus newStatus, CancellationToken ct = default);
    Task<bool> CancelOrderAsync(long id, CancellationToken ct = default);
}
