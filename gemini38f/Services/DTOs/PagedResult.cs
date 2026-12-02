namespace BlazorEfCoreTutorial.Services.DTOs;

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public int TotalCount { get; init; }

    public PagedResult() { }

    public PagedResult(IReadOnlyList<T> items, int totalCount)
    {
        Items = items;
        TotalCount = totalCount;
    }
}

public class GridDataRequest
{
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 10;
    public string? SortLabel { get; set; }
    public bool SortDescending { get; set; }
    public string? SearchTerm { get; set; }
    public string? Category { get; set; }
    public int? Status { get; set; }
}
