using System.ComponentModel.DataAnnotations;

namespace CleanBlazorEfCore.Application.DTOs.Customers;

/// <summary>
/// 고객 정보 수정용 DTO
/// </summary>
public class CustomerUpdateDto
{
    [Required(ErrorMessage = "고객 ID는 필수입니다.")]
    public string CustId { get; set; } = string.Empty;

    [Required(ErrorMessage = "고객명을 입력해 주십시오.")]
    [StringLength(100, ErrorMessage = "고객명은 100자 이하로 입력해 주십시오.")]
    public string CustNm { get; set; } = string.Empty;

    /// <summary>
    /// 변경할 비밀번호 (입력하지 않으면 기존 비밀번호 유지)
    /// </summary>
    [StringLength(100, MinimumLength = 4, ErrorMessage = "비밀번호를 변경하려면 4자 이상 입력해 주십시오.")]
    public string? NewPassword { get; set; }
}
