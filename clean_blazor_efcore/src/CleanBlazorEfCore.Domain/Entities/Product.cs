using CleanBlazorEfCore.Domain.Enums;
using CleanBlazorEfCore.Domain.ValueObjects;

namespace CleanBlazorEfCore.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    // EF Core 10 ComplexProperty (값 객체 매핑)
    public ProductPricing Pricing { get; set; } = new(0, 0, 0);

    public int StockQuantity { get; set; }
    public ProductStatus Status { get; set; } = ProductStatus.Active;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // EF Core 낙관적 동시성 제어용 RowVersion 토큰
    public byte[]? RowVersion { get; set; }
}
