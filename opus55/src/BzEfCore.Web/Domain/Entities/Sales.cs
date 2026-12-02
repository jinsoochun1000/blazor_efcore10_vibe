using BzEfCore.Web.Domain.Common;
using BzEfCore.Web.Domain.ValueObjects;

namespace BzEfCore.Web.Domain.Entities;

/// <summary>고객사 (TB_CUSTOMER) - ComplexProperty(주소) + JSON ComplexCollection(담당자)</summary>
public class Customer : AuditableEntity, ISoftDelete
{
    public int Id { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string? BizRegNo { get; set; }
    public string? CeoName { get; set; }
    /// <summary>고객유형 (공통코드 CUST_TYPE)</summary>
    public string TypeCode { get; set; } = string.Empty;
    /// <summary>고객등급 (공통코드 CUST_GRADE)</summary>
    public string GradeCode { get; set; } = string.Empty;
    /// <summary>지역 (공통코드 REGION)</summary>
    public string RegionCode { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public decimal CreditLimit { get; set; }
    public string? Memo { get; set; }
    public Address Address { get; set; } = new();
    /// <summary>담당자 목록 → ContactsJson 컬럼(JSON 배열)</summary>
    public List<CustomerContact> Contacts { get; set; } = [];

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public byte[] RowVersion { get; set; } = [];

    public ICollection<Order> Orders { get; set; } = [];
}

/// <summary>상품 분류 (TB_PRODUCT_CATEGORY)</summary>
public class ProductCategory : AuditableEntity
{
    public int Id { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsUse { get; set; } = true;

    public ICollection<Product> Products { get; set; } = [];
}

/// <summary>상품 (TB_PRODUCT) - JSON ComplexProperty(사양) + Primitive Collection(태그) + RowVersion</summary>
public class Product : AuditableEntity, ISoftDelete
{
    public int Id { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    /// <summary>단위 (공통코드 UNIT)</summary>
    public string UnitCode { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal CostPrice { get; set; }
    public int StockQty { get; set; }
    public int SafetyStock { get; set; }
    public bool IsActive { get; set; } = true;
    /// <summary>상품 사양 → SpecJson 컬럼(JSON 객체)</summary>
    public ProductSpec Spec { get; set; } = new();
    /// <summary>태그 → Tags 컬럼(JSON 문자열 배열, Primitive Collection)</summary>
    public List<string> Tags { get; set; } = [];

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public byte[] RowVersion { get; set; } = [];

    public ProductCategory Category { get; set; } = null!;
}

/// <summary>주문 헤더 (TB_ORDER)</summary>
public class Order : AuditableEntity
{
    public int Id { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public int CustomerId { get; set; }
    /// <summary>영업 담당 사원</summary>
    public int EmpId { get; set; }
    /// <summary>주문상태 (공통코드 ORDER_STATUS)</summary>
    public string StatusCode { get; set; } = string.Empty;
    /// <summary>결제수단 (공통코드 PAY_METHOD)</summary>
    public string PayMethodCode { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateOnly? DeliveryDate { get; set; }
    public string? Memo { get; set; }
    public Address ShipAddress { get; set; } = new();
    public byte[] RowVersion { get; set; } = [];

    public Customer Customer { get; set; } = null!;
    public Employee Employee { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = [];
}

/// <summary>주문 상세 (TB_ORDER_ITEM) - Amount 는 DB 계산 열(Computed Column, PERSISTED)</summary>
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int LineNo { get; set; }
    public int ProductId { get; set; }
    public int Qty { get; set; }
    public decimal UnitPrice { get; set; }
    /// <summary>[Qty] * [UnitPrice] (DB 계산 열, 읽기 전용)</summary>
    public decimal Amount { get; private set; }

    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
