namespace BlazorEfCoreTutorial.Domain.Entities;

/// <summary>
/// EF Core 10 실행 감사 로그 엔티티
/// (ExecuteUpdateAsync, ExecuteDeleteAsync, 동시성 테스트 등 실행 기록)
/// </summary>
public class AuditLog
{
    public long Id { get; set; }
    public string OperationType { get; set; } = string.Empty; // e.g. "BulkUpdate", "BulkDelete", "ConcurrencyTest", "JsonQuery"
    public string Description { get; set; } = string.Empty;
    public int AffectedRows { get; set; }
    public long ElapsedMilliseconds { get; set; }
    public string? Details { get; set; }
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
}
