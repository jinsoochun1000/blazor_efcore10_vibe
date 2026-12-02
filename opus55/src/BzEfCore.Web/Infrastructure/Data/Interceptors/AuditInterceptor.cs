using BzEfCore.Web.Domain.Common;
using BzEfCore.Web.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BzEfCore.Web.Infrastructure.Data.Interceptors;

/// <summary>
/// SaveChanges 인터셉터: 감사 컬럼 자동 기록 + Remove() 호출을 논리 삭제로 전환.
/// ※ ExecuteUpdateAsync / ExecuteDeleteAsync 는 Change Tracker 를 우회하므로 이 인터셉터가 동작하지 않는다.
/// </summary>
public sealed class AuditInterceptor(ICurrentUserAccessor currentUser, TimeProvider timeProvider) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ApplyAudit(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        ApplyAudit(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ApplyAudit(DbContext? context)
    {
        if (context is null) return;

        var now = timeProvider.GetLocalNow().DateTime;
        var user = currentUser.UserName;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            // Remove() → 논리 삭제(Soft Delete)로 전환
            if (entry is { State: EntityState.Deleted, Entity: ISoftDelete softDelete })
            {
                entry.State = EntityState.Modified;
                softDelete.IsDeleted = true;
                softDelete.DeletedAt = now;
            }

            if (entry.Entity is not AuditableEntity auditable) continue;

            switch (entry.State)
            {
                case EntityState.Added:
                    auditable.CreatedAt = now;
                    auditable.CreatedBy = user;
                    break;
                case EntityState.Modified:
                    auditable.UpdatedAt = now;
                    auditable.UpdatedBy = user;
                    // 생성 정보는 수정 시 덮어쓰지 않음
                    entry.Property(nameof(AuditableEntity.CreatedAt)).IsModified = false;
                    entry.Property(nameof(AuditableEntity.CreatedBy)).IsModified = false;
                    break;
            }
        }
    }
}
