using BlazorEfCoreTutorial.Domain.Enums;

namespace BlazorEfCoreTutorial.Domain.Entities;

/// <summary>
/// 상품 엔티티 (EF Core 10 주요 기능 검증용)
/// - ComplexProperty (값 객체: SupplierContact)
/// - ToJson() (JSON 컬럼: Attributes)
/// - IsRowVersion() (낙관적 동시성 제어: RowVersion)
/// </summary>
public class Product
{
    public long Id { get; set; }

    /// <summary>
    /// 상품 고유 코드 (SKU)
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 상품명
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 카테고리 (전자기기, 가구, 사무용품, 소모품 등)
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// 판매 단가
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// 재고 수량
    /// </summary>
    public int StockQuantity { get; set; }

    /// <summary>
    /// 상품 판매 상태
    /// </summary>
    public ProductStatus Status { get; set; } = ProductStatus.Sale;

    /// <summary>
    /// EF Core 10 Complex Property (값 객체)
    /// </summary>
    public SupplierContact SupplierContact { get; set; } = new();

    /// <summary>
    /// EF Core 10 JSON 컬럼 매핑
    /// </summary>
    public ProductAttributes Attributes { get; set; } = new();

    /// <summary>
    /// 낙관적 동시성 제어 토큰 (SQL Server ROWVERSION)
    /// </summary>
    public byte[] RowVersion { get; set; } = [];

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
