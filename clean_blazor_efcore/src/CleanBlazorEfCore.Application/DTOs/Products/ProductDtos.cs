using System.ComponentModel.DataAnnotations;
using CleanBlazorEfCore.Domain.Enums;

namespace CleanBlazorEfCore.Application.DTOs.Products;

public class ProductDto
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    // ComplexProperty 가격 정보 분해 노출
    public decimal UnitPrice { get; set; }
    public decimal CostPrice { get; set; }
    public decimal DiscountRate { get; set; }
    public decimal FinalPrice { get; set; }

    public int StockQuantity { get; set; }
    public ProductStatus Status { get; set; }
    public string StatusText => Status switch
    {
        ProductStatus.Active => "판매중",
        ProductStatus.OutOfStock => "품절",
        ProductStatus.Discontinued => "단종",
        _ => "기타"
    };

    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public byte[]? RowVersion { get; set; }
}

public class ProductCreateDto
{
    [Required(ErrorMessage = "SKU 코드는 필수 입력 항목입니다.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "SKU 코드는 3~50자 사이여야 합니다.")]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "상품명은 필수 입력 항목입니다.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "상품명은 2~200자 사이여야 합니다.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "상세 설명은 최대 1000자까지 가능합니다.")]
    public string? Description { get; set; }

    [Range(0, 1_000_000_000, ErrorMessage = "판매가는 0원 이상이어야 합니다.")]
    public decimal UnitPrice { get; set; }

    [Range(0, 1_000_000_000, ErrorMessage = "원가는 0원 이상이어야 합니다.")]
    public decimal CostPrice { get; set; }

    [Range(0.0, 100.0, ErrorMessage = "할인율은 0%에서 100% 사이여야 합니다.")]
    public decimal DiscountRate { get; set; }

    [Range(0, 1_000_000, ErrorMessage = "재고 수량은 0개 이상이어야 합니다.")]
    public int StockQuantity { get; set; }

    public ProductStatus Status { get; set; } = ProductStatus.Active;

    [Range(1, int.MaxValue, ErrorMessage = "카테고리를 반드시 선택해 주십시오.")]
    public int CategoryId { get; set; }
}

public class ProductUpdateDto : ProductCreateDto
{
    [Required]
    public int Id { get; set; }

    public byte[]? RowVersion { get; set; }
}

public class ProductFilterDto
{
    public string? SearchText { get; set; }
    public int? CategoryId { get; set; }
    public ProductStatus? Status { get; set; }
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 10;
}
