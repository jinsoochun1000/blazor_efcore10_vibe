using BzEfCore.Web.Domain.Constants;
using BzEfCore.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BzEfCore.Web.Infrastructure.Data.Configurations;

public sealed class CommCodeGroupConfiguration : IEntityTypeConfiguration<CommCodeGroup>
{
    public void Configure(EntityTypeBuilder<CommCodeGroup> b)
    {
        b.ToTable("TB_COMM_CODE_GROUP", t => t.HasComment("공통코드 그룹"));
        b.HasKey(e => e.GroupCode);
        b.Property(e => e.GroupCode).HasMaxLength(30).IsUnicode(false);
        b.Property(e => e.GroupName).HasMaxLength(100).IsRequired();
        b.Property(e => e.Description).HasMaxLength(500);
        b.Property(e => e.IsUse).HasDefaultValue(true);
        b.ConfigureAudit();

        // 그룹 삭제 시 상세코드 DB 레벨 CASCADE → ExecuteDeleteAsync 와도 호환
        b.HasMany(e => e.Codes).WithOne(e => e.Group)
            .HasForeignKey(e => e.GroupCode)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class CommCodeConfiguration : IEntityTypeConfiguration<CommCode>
{
    public void Configure(EntityTypeBuilder<CommCode> b)
    {
        b.ToTable("TB_COMM_CODE", t => t.HasComment("공통코드 상세"));
        b.HasKey(e => new { e.GroupCode, e.Code });     // 복합 기본키
        b.Property(e => e.GroupCode).HasMaxLength(30).IsUnicode(false);
        b.Property(e => e.Code).HasMaxLength(30).IsUnicode(false);
        b.Property(e => e.CodeName).HasMaxLength(100).IsRequired();
        b.Property(e => e.Attr1).HasMaxLength(100);
        b.Property(e => e.Attr2).HasMaxLength(100);
        b.Property(e => e.Remark).HasMaxLength(500);
        b.Property(e => e.IsUse).HasDefaultValue(true);
        b.HasIndex(e => new { e.GroupCode, e.SortOrder });
        b.ConfigureAudit();
    }
}

public sealed class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> b)
    {
        b.ToTable("TB_DEPT", t => t.HasComment("부서"));
        b.Property(e => e.DeptCode).HasMaxLength(20).IsUnicode(false);
        b.Property(e => e.DeptName).HasMaxLength(100).IsRequired();
        b.HasIndex(e => e.DeptCode).IsUnique();
        b.HasIndex(e => e.ManagerEmpId);
        b.Property(e => e.IsUse).HasDefaultValue(true);
        b.ConfigureAudit();

        // 자기참조 계층: 상위 부서 삭제 시 하위 부서 보호 (Restrict)
        b.HasOne(e => e.Parent).WithMany(e => e.Children)
            .HasForeignKey(e => e.ParentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> b)
    {
        b.ToTable("TB_EMP", t =>
        {
            t.HasComment("사원");
            t.HasCheckConstraint("CK_TB_EMP_Salary", "[Salary] >= 0");
        });
        b.Property(e => e.EmpNo).HasMaxLength(20).IsUnicode(false);
        b.Property(e => e.EmpName).HasMaxLength(50).IsRequired();
        b.Property(e => e.EmpNameEn).HasMaxLength(100);
        b.Property(e => e.PositionCode).HasMaxLength(30).IsUnicode(false);
        b.Property(e => e.StatusCode).HasMaxLength(30).IsUnicode(false);
        b.Property(e => e.Email).HasMaxLength(100);
        b.Property(e => e.Phone).HasMaxLength(20).IsUnicode(false);
        b.Property(e => e.Salary).HasPrecision(18, 0);
        b.Property(e => e.RowVersion).IsRowVersion();       // 낙관적 동시성 토큰
        b.ComplexProperty(e => e.Address, a => a.MapAddress());  // 값 객체 → 컬럼 펼침
        b.ConfigureAudit();

        b.HasIndex(e => e.EmpNo).IsUnique();
        b.HasIndex(e => new { e.DeptId, e.StatusCode });
        b.HasIndex(e => e.EmpName);

        b.HasOne(e => e.Dept).WithMany(d => d.Employees)
            .HasForeignKey(e => e.DeptId)
            .OnDelete(DeleteBehavior.Restrict);

        // EF Core 10 Named Query Filter: 필요 시 IgnoreQueryFilters(["SoftDelete"]) 로 이 필터만 선택 해제
        b.HasQueryFilter(QueryFilterNames.SoftDelete, e => !e.IsDeleted);
    }
}
