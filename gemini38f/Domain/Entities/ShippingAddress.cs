namespace BlazorEfCoreTutorial.Domain.Entities;

/// <summary>
/// EF Core 10 Complex Property (값 객체 - Value Object)
/// 배송지 주소 정보
/// </summary>
public record ShippingAddress
{
    public string PostalCode { get; init; } = string.Empty;
    public string Street { get; init; } = string.Empty;
    public string DetailAddress { get; init; } = string.Empty;
    public string? Note { get; init; }

    public ShippingAddress() { }

    public ShippingAddress(string postalCode, string street, string detailAddress, string? note = null)
    {
        PostalCode = postalCode;
        Street = street;
        DetailAddress = detailAddress;
        Note = note;
    }
}
