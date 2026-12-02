using BzEfCore.Web.Domain.Common;
using BzEfCore.Web.Domain.ValueObjects;

namespace BzEfCore.Web.Domain.Entities;

/// <summary>부서 (TB_DEPT) - 자기참조(Self-Reference) 계층 구조</summary>
public class Department : AuditableEntity
{
    public int Id { get; set; }
    public string DeptCode { get; set; } = string.Empty;
    public string DeptName { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    /// <summary>부서장 사원 ID. 내비게이션 없이 컬럼만 둔다 → EF Core 10 LeftJoin 연산자 학습용</summary>
    public int? ManagerEmpId { get; set; }
    public int SortOrder { get; set; }
    public bool IsUse { get; set; } = true;

    public Department? Parent { get; set; }
    public ICollection<Department> Children { get; set; } = [];
    public ICollection<Employee> Employees { get; set; } = [];
}

/// <summary>사원 (TB_EMP) - Soft Delete + RowVersion 동시성 + ComplexProperty(주소)</summary>
public class Employee : AuditableEntity, ISoftDelete
{
    public int Id { get; set; }
    public string EmpNo { get; set; } = string.Empty;
    public string EmpName { get; set; } = string.Empty;
    public string? EmpNameEn { get; set; }
    public int DeptId { get; set; }
    /// <summary>직급 (공통코드 POSITION)</summary>
    public string PositionCode { get; set; } = string.Empty;
    /// <summary>재직상태 (공통코드 EMP_STATUS)</summary>
    public string StatusCode { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public DateOnly HireDate { get; set; }
    public DateOnly? BirthDate { get; set; }
    public decimal Salary { get; set; }
    public Address Address { get; set; } = new();

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public byte[] RowVersion { get; set; } = [];

    public Department Dept { get; set; } = null!;
    public ICollection<Order> Orders { get; set; } = [];
}
