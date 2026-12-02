namespace CleanBlazorEfCore.Domain.ValueObjects;

/// <summary>
/// EF Core 10 ComplexProperty(복합 속성) 매핑 데모용 가격 정보 값 객체
/// </summary>
public record ProductPricing
{
    public decimal UnitPrice { get; init; }
    public decimal CostPrice { get; init; }
    public decimal DiscountRate { get; init; } // 0.00 ~ 1.00

    public ProductPricing() { }

    public ProductPricing(decimal unitPrice, decimal costPrice, decimal discountRate = 0)
    {
        UnitPrice = unitPrice;
        CostPrice = costPrice;
        DiscountRate = discountRate;
    }

    /// <summary>
    /// 할인율 적용 후 최종 판매가
    /// </summary>
    public decimal FinalPrice => UnitPrice * (1.0m - (DiscountRate / 100.0m));
}
