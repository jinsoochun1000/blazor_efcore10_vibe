namespace CleanBlazorEfCore.Application.DTOs.Customers;

/// <summary>
/// 고객 검색 및 페이징 조건 DTO
/// </summary>
public class CustomerFilterDto
{
    /// <summary>
    /// 검색어 (고객 ID 또는 고객명)
    /// </summary>
    public string? SearchText { get; set; }

    /// <summary>
    /// 정렬 기준 속성 (custId, custNm)
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>
    /// 내림차순 정렬 여부
    /// </summary>
    public bool SortDescending { get; set; }

    /// <summary>
    /// 페이지 번호 (0부터 시작)
    /// </summary>
    public int PageIndex { get; set; } = 0;

    /// <summary>
    /// 페이지당 행 수
    /// </summary>
    public int PageSize { get; set; } = 10;
}
