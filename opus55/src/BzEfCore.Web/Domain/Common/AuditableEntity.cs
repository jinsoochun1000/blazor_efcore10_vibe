namespace BzEfCore.Web.Domain.Common;

/// <summary>
/// 생성/수정 감사(Audit) 컬럼을 가지는 엔티티의 기반 클래스.
/// 값은 <c>AuditInterceptor</c>(SaveChanges 인터셉터)가 자동으로 채운다.
/// ※ ExecuteUpdate/ExecuteDelete 는 Change Tracker 를 거치지 않으므로 서비스에서 직접 설정해야 한다.
/// </summary>
public abstract class AuditableEntity
{
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

/// <summary>
/// 논리 삭제(Soft Delete) 대상 엔티티. EF Core 10 의 Named Query Filter("SoftDelete")가 자동 적용된다.
/// </summary>
public interface ISoftDelete
{
    bool IsDeleted { get; set; }
    DateTime? DeletedAt { get; set; }
}
