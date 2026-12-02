namespace BlazorEfCoreTutorial.Domain.Entities;

/// <summary>
/// 주문 상세 품목 엔티티
/// </summary>
public class OrderItem
{
    public long Id { get; set; }

    public long OrderId { get; set; }
    public Order? Order { get; set; }

    public long ProductId { get; set; }
    public Product? Product { get; set; }

    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal SubTotal { get; set; }
}
