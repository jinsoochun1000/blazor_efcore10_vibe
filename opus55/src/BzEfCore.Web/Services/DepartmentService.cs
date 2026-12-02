using BzEfCore.Web.Domain.Entities;
using BzEfCore.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BzEfCore.Web.Services;

public record DepartmentDto
{
    public int Id { get; init; }
    public string DeptCode { get; init; } = string.Empty;
    public string DeptName { get; init; } = string.Empty;
    public int? ParentId { get; init; }
    public string? ParentDeptName { get; init; }
    public int? ManagerEmpId { get; init; }
    public string? ManagerEmpName { get; init; }
    public int SortOrder { get; init; }
    public bool IsUse { get; init; }
    public int EmployeeCount { get; init; }
}

public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAllDepartmentsAsync();
    Task<List<Department>> GetDepartmentTreeAsync();
    Task<Department?> GetDepartmentByIdAsync(int id);
    Task SaveDepartmentAsync(Department department);
    Task DeleteDepartmentAsync(int id);
}

public sealed class DepartmentService(
    IDbContextFactory<AppDbContext> dbFactory,
    ILogger<DepartmentService> logger) : IDepartmentService
{
    public async Task<List<DepartmentDto>> GetAllDepartmentsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        // EF Core LeftJoin: 부서장 사원 및 상위 부서 정보 프로젝션
        var query = from d in db.Departments.AsNoTracking()
                    join p in db.Departments.AsNoTracking() on d.ParentId equals p.Id into pGroup
                    from parent in pGroup.DefaultIfEmpty()
                    join m in db.Employees.AsNoTracking() on d.ManagerEmpId equals m.Id into mGroup
                    from manager in mGroup.DefaultIfEmpty()
                    orderby d.SortOrder, d.DeptCode
                    select new DepartmentDto
                    {
                        Id = d.Id,
                        DeptCode = d.DeptCode,
                        DeptName = d.DeptName,
                        ParentId = d.ParentId,
                        ParentDeptName = parent != null ? parent.DeptName : null,
                        ManagerEmpId = d.ManagerEmpId,
                        ManagerEmpName = manager != null ? manager.EmpName : null,
                        SortOrder = d.SortOrder,
                        IsUse = d.IsUse,
                        EmployeeCount = d.Employees.Count(e => !e.IsDeleted)
                    };

        return await query.ToListAsync();
    }

    public async Task<List<Department>> GetDepartmentTreeAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Departments
            .AsNoTracking()
            .Where(d => d.ParentId == null)
            .Include(d => d.Children)
                .ThenInclude(c => c.Children)
            .OrderBy(d => d.SortOrder)
            .ToListAsync();
    }

    public async Task<Department?> GetDepartmentByIdAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task SaveDepartmentAsync(Department department)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        if (department.Id == 0)
        {
            db.Departments.Add(department);
        }
        else
        {
            db.Departments.Update(department);
        }
        await db.SaveChangesAsync();
    }

    public async Task DeleteDepartmentAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        // 하위 부서나 소속 사원이 있는지 검사
        bool hasChildren = await db.Departments.AnyAsync(d => d.ParentId == id);
        if (hasChildren)
        {
            throw new InvalidOperationException("하위 부서가 존재하는 부서는 삭제할 수 없습니다.");
        }

        bool hasEmployees = await db.Employees.AnyAsync(e => e.DeptId == id && !e.IsDeleted);
        if (hasEmployees)
        {
            throw new InvalidOperationException("소속 사원이 존재하는 부서는 삭제할 수 없습니다. 사원을 먼저 이동하세요.");
        }

        await db.Departments
            .Where(d => d.Id == id)
            .ExecuteDeleteAsync();
    }
}
