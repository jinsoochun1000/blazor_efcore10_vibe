namespace BzEfCore.Web.Domain.ValueObjects;

/// <summary>
/// 주소 값 객체. EF Core <c>ComplexProperty</c> 로 소유 엔티티 테이블의 컬럼(ZipCode, Address1, Address2)으로 펼쳐 매핑된다.
/// 별도 키(Identity)가 없고, 소유 엔티티와 생명주기를 같이 한다.
/// </summary>
public sealed class Address
{
    public string? ZipCode { get; set; }
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }

    public override string ToString() =>
        string.IsNullOrWhiteSpace(Address1) ? string.Empty : $"({ZipCode}) {Address1} {Address2}".Trim();
}

/// <summary>
/// 상품 사양 값 객체. EF Core 10 의 <c>ComplexProperty(...).ToJson()</c> 으로 단일 JSON 컬럼(SpecJson)에 저장된다.
/// </summary>
public sealed class ProductSpec
{
    public string? Manufacturer { get; set; }
    public string? Origin { get; set; }
    public string? Model { get; set; }
    public string? Color { get; set; }
    public decimal? WeightKg { get; set; }
    public int WarrantyMonths { get; set; }
}

/// <summary>
/// 고객 담당자 값 객체. EF Core 10 의 <c>ComplexCollection(...).ToJson()</c> 으로 JSON 배열 컬럼(ContactsJson)에 저장된다.
/// </summary>
public sealed class CustomerContact
{
    public string Name { get; set; } = string.Empty;
    public string? Position { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsPrimary { get; set; }
}
