namespace CleanBlazorEfCore.Application.DTOs.Customers;

/// <summary>
/// 고객 조회용 DTO (TB_CUST)
/// </summary>
public class CustomerDto
{
    public string CustId { get; set; } = string.Empty;
    public string CustNm { get; set; } = string.Empty;
    public string PasswdHash { get; set; } = string.Empty;

    /// <summary>
    /// UI 표시용 마스킹된 비밀번호 해시
    /// </summary>
    public string MaskedHash => string.IsNullOrEmpty(PasswdHash)
        ? string.Empty
        : PasswdHash.Length > 16
            ? string.Concat(PasswdHash.AsSpan(0, 8), "...", PasswdHash.AsSpan(PasswdHash.Length - 8))
            : "********";
}
