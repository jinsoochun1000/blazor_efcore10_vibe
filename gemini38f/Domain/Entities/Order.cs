using BlazorEfCoreTutorial.Domain.Enums;

namespace BlazorEfCoreTutorial.Domain.Entities;

/// <summary>
/// 주문 엔티티 (1:N 연관관계, ComplexProperty 배송주소, ConcurrencyToken 적용)
/// </summary>
public class Order
{
    public long Id { get; set; }

    /// <summary>
    /// 주문 번호 (예: ORD-20261019-0001)
    /// </summary>
    public string OrderNumber { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;

    /// <summary>
    /// EF Core 10 Complex Property (값 객체: 배송지)
    /// </summary>
    public ShippingAddress ShippingAddress { get; set; } = new();

    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }

    /// <summary>
    /// 동시성 제어 토큰
    /// </summary>
    public byte[] RowVersion { get; set; } = [];

    /// <summary>
    /// 주문 상세 품목 (1:N)
    /// </summary>
    public ICollection<OrderItem> Items { get; set; } = [];
}
