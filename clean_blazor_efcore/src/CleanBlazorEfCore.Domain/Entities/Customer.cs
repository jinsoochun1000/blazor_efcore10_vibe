namespace CleanBlazorEfCore.Domain.Entities;

/// <summary>
/// TB_CUST 테이블 매핑 고객 엔티티
/// </summary>
public class Customer
{
    /// <summary>
    /// 고객 ID (CUST_ID, varchar(50), PK)
    /// </summary>
    public string CustId { get; set; } = string.Empty;

    /// <summary>
    /// 고객명 (CUST_NM, nvarchar(100))
    /// </summary>
    public string CustNm { get; set; } = string.Empty;

    /// <summary>
    /// 비밀번호 해시 (PASSWD_HASH, varchar(256))
    /// </summary>
    public string PasswdHash { get; set; } = string.Empty;
}
