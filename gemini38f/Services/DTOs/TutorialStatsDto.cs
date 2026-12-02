namespace BlazorEfCoreTutorial.Services.DTOs;

public class TutorialStatsDto
{
    public int TotalProducts { get; set; }
    public int SaleProducts { get; set; }
    public int SoldOutProducts { get; set; }
    public int SuspendedProducts { get; set; }
    public int TotalOrders { get; set; }
    public decimal TotalSalesAmount { get; set; }
    public int TotalAuditLogs { get; set; }
    public int JsonIndexedItems { get; set; }
}

public class BulkOperationResult
{
    public bool Success { get; set; }
    public int AffectedRows { get; set; }
    public long ElapsedMilliseconds { get; set; }
    public string Message { get; set; } = string.Empty;
    public string GeneratedSqlHint { get; set; } = string.Empty;
}

public class AuditLogDto
{
    public long Id { get; set; }
    public string OperationType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int AffectedRows { get; set; }
    public long ElapsedMilliseconds { get; set; }
    public string? Details { get; set; }
    public DateTime ExecutedAt { get; set; }
}
