using System.ComponentModel.DataAnnotations;

namespace CleanBlazorEfCore.Application.DTOs.Customers;

/// <summary>
/// 고객 신규 등록용 DTO
/// </summary>
public class CustomerCreateDto
{
    [Required(ErrorMessage = "고객 ID를 입력해 주십시오.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "고객 ID는 3자 이상 50자 이하로 입력해 주십시오.")]
    [RegularExpression(@"^[a-zA-Z0-9_\-]+$", ErrorMessage = "고객 ID는 영문, 숫자, 하이픈(-), 언더스코어(_)만 사용할 수 있습니다.")]
    public string CustId { get; set; } = string.Empty;

    [Required(ErrorMessage = "고객명을 입력해 주십시오.")]
    [StringLength(100, ErrorMessage = "고객명은 100자 이하로 입력해 주십시오.")]
    public string CustNm { get; set; } = string.Empty;

    [Required(ErrorMessage = "비밀번호를 입력해 주십시오.")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "비밀번호는 4자 이상 입력해 주십시오.")]
    public string Password { get; set; } = string.Empty;
}
