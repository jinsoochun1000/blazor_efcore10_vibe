namespace BzEfCore.Web.Services.Common;

/// <summary>
/// 서버 사이드 페이징/정렬/필터링 공통 요청 매개변수
/// </summary>
public record GridQueryRequest
{
    public int Page { get; init; } = 0;
    public int PageSize { get; init; } = 10;
    public string? SortBy { get; init; }
    public bool SortDescending { get; init; }
    public string? SearchText { get; init; }
}

/// <summary>
/// 서버 사이드 페이징 결과 DTO
/// </summary>
public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount);
