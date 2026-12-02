using BzEfCore.Web.Domain.Common;
using BzEfCore.Web.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BzEfCore.Web.Infrastructure.Data.Configurations;

/// <summary>Fluent API 공통 설정 확장 메서드</summary>
internal static class ConfigurationExtensions
{
    /// <summary>감사(Audit) 컬럼 공통 설정</summary>
    public static EntityTypeBuilder<T> ConfigureAudit<T>(this EntityTypeBuilder<T> b) where T : AuditableEntity
    {
        b.Property(e => e.CreatedAt).HasDefaultValueSql("SYSDATETIME()");
        b.Property(e => e.CreatedBy).HasMaxLength(50);
        b.Property(e => e.UpdatedBy).HasMaxLength(50);
        return b;
    }

    /// <summary>주소 ComplexProperty 의 컬럼명/길이 설정 (prefix 로 컬럼명 구분)</summary>
    public static void MapAddress(this ComplexPropertyBuilder<Address> a, string prefix = "")
    {
        a.Property(x => x.ZipCode).HasColumnName($"{prefix}ZipCode").HasMaxLength(10);
        a.Property(x => x.Address1).HasColumnName($"{prefix}Address1").HasMaxLength(200);
        a.Property(x => x.Address2).HasColumnName($"{prefix}Address2").HasMaxLength(200);
    }
}
