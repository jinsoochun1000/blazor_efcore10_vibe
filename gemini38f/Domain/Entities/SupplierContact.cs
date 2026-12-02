namespace BlazorEfCoreTutorial.Domain.Entities;

/// <summary>
/// EF Core 10 Complex Property (값 객체 - Value Object)
/// 공급업체 연락처 정보
/// </summary>
public record SupplierContact
{
    public string ContactPerson { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;

    public SupplierContact() { }

    public SupplierContact(string contactPerson, string email, string phone)
    {
        ContactPerson = contactPerson;
        Email = email;
        Phone = phone;
    }
}
