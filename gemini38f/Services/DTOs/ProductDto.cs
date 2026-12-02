using System.ComponentModel.DataAnnotations;
using BlazorEfCoreTutorial.Domain.Enums;

namespace BlazorEfCoreTutorial.Services.DTOs;

public class ProductDto
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public ProductStatus Status { get; set; }

    // Complex Property (공급업체)
    public string SupplierContactPerson { get; set; } = string.Empty;
    public string SupplierEmail { get; set; } = string.Empty;
    public string SupplierPhone { get; set; } = string.Empty;

    // JSON Column
    public string Manufacturer { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public int WarrantyMonths { get; set; }
    public List<string> Tags { get; set; } = [];
    public Dictionary<string, string> Specs { get; set; } = [];

    // 동시성 제어 토큰
    public byte[] RowVersion { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class ProductCreateUpdateDto
{
    [Required(ErrorMessage = "상품 코드를 입력해주세요.")]
    [StringLength(50, ErrorMessage = "상품 코드는 최대 50자까지 입력 가능합니다.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "상품명을 입력해주세요.")]
    [StringLength(150, ErrorMessage = "상품명은 최대 150자까지 입력 가능합니다.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "카테고리를 선택하거나 입력해주세요.")]
    public string Category { get; set; } = string.Empty;

    [Range(0, 100000000, ErrorMessage = "가격은 0원 이상 1억원 이하이어야 합니다.")]
    public decimal Price { get; set; }

    [Range(0, 999999, ErrorMessage = "재고 수량은 0개 이상이어야 합니다.")]
    public int StockQuantity { get; set; }

    public ProductStatus Status { get; set; } = ProductStatus.Sale;

    // Complex Property 매핑 필드
    [Required(ErrorMessage = "담당자명을 입력해주세요.")]
    public string SupplierContactPerson { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "유효한 이메일 형식을 입력해주세요.")]
    public string SupplierEmail { get; set; } = string.Empty;

    public string SupplierPhone { get; set; } = string.Empty;

    // JSON Column 매핑 필드
    public string Manufacturer { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public int WarrantyMonths { get; set; } = 12;
    public string TagsInput { get; set; } = string.Empty; // 쉼표 구분 입력
}
