using System.Linq.Expressions;
using BzEfCore.Web.Domain.Constants;
using BzEfCore.Web.Domain.Entities;
using BzEfCore.Web.Infrastructure.Data;
using BzEfCore.Web.Services.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BzEfCore.Web.Services;

public record EmployeeFilterDto : GridQueryRequest
{
    public int? DeptId { get; init; }
    public string? PositionCode { get; init; }
    public string? StatusCode { get; init; }
    public bool IncludeDeleted { get; init; }
}

public interface IEmployeeService
{
    Task<PagedResult<Employee>> GetEmployeesAsync(EmployeeFilterDto filter);
    Task<Employee?> GetEmployeeByIdAsync(int id, bool includeDeleted = false);
    Task SaveEmployeeAsync(Employee employee);
    Task SoftDeleteEmployeeAsync(int id);
    Task HardDeleteEmployeeAsync(int id);
    Task<int> BulkUpdateDepartmentAsync(IEnumerable<int> employeeIds, int newDeptId);
    Task<int> BulkUpdateSalaryAsync(int deptId, decimal percentage);
    Task<int> BulkUpdateStatusAsync(IEnumerable<int> employeeIds, string newStatusCode);
}

public sealed class EmployeeService(
    IDbContextFactory<AppDbContext> dbFactory,
    ILogger<EmployeeService> logger) : IEmployeeService
{
    public async Task<PagedResult<Employee>> GetEmployeesAsync(EmployeeFilterDto filter)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var query = db.Employees
            .AsNoTracking()
            .Include(e => e.Dept)
            .AsQueryable();

        // EF Core 10: 삭제된 데이터 포함 여부에 따라 Named Query Filter 무시
        if (filter.IncludeDeleted)
        {
            query = query.IgnoreQueryFilters([QueryFilterNames.SoftDelete]);
        }

        // 검색어 필터링 (사번, 이름, 이메일, 전화번호, 주소)
        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var search = filter.SearchText.Trim();
            query = query.Where(e =>
                e.EmpNo.Contains(search) ||
                e.EmpName.Contains(search) ||
                (e.Email != null && e.Email.Contains(search)) ||
                (e.Phone != null && e.Phone.Contains(search)) ||
                e.Address.Address1.Contains(search));
        }

        // 부서 필터
        if (filter.DeptId.HasValue && filter.DeptId.Value > 0)
        {
            query = query.Where(e => e.DeptId == filter.DeptId.Value);
        }

        // 직급 필터
        if (!string.IsNullOrWhiteSpace(filter.PositionCode))
        {
            query = query.Where(e => e.PositionCode == filter.PositionCode);
        }

        // 상태 필터
        if (!string.IsNullOrWhiteSpace(filter.StatusCode))
        {
            query = query.Where(e => e.StatusCode == filter.StatusCode);
        }

        int totalCount = await query.CountAsync();

        // 정렬
        query = filter.SortBy switch
        {
            nameof(Employee.EmpNo) => filter.SortDescending ? query.OrderByDescending(e => e.EmpNo) : query.OrderBy(e => e.EmpNo),
            nameof(Employee.EmpName) => filter.SortDescending ? query.OrderByDescending(e => e.EmpName) : query.OrderBy(e => e.EmpName),
            nameof(Employee.Salary) => filter.SortDescending ? query.OrderByDescending(e => e.Salary) : query.OrderBy(e => e.Salary),
            nameof(Employee.HireDate) => filter.SortDescending ? query.OrderByDescending(e => e.HireDate) : query.OrderBy(e => e.HireDate),
            nameof(Employee.PositionCode) => filter.SortDescending ? query.OrderByDescending(e => e.PositionCode) : query.OrderBy(e => e.PositionCode),
            nameof(Employee.StatusCode) => filter.SortDescending ? query.OrderByDescending(e => e.StatusCode) : query.OrderBy(e => e.StatusCode),
            _ => query.OrderBy(e => e.Dept.SortOrder).ThenBy(e => e.EmpNo)
        };

        // 페이징
        var items = await query
            .Skip(filter.Page * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Employee>(items, totalCount);
    }

    public async Task<Employee?> GetEmployeeByIdAsync(int id, bool includeDeleted = false)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var query = db.Employees
            .AsNoTracking()
            .Include(e => e.Dept)
            .AsQueryable();

        if (includeDeleted)
        {
            query = query.IgnoreQueryFilters([QueryFilterNames.SoftDelete]);
        }

        return await query.FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task SaveEmployeeAsync(Employee employee)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        try
        {
            if (employee.Id == 0)
            {
                db.Employees.Add(employee);
            }
            else
            {
                // RowVersion 낙관적 동시성 검증을 위해 Update
                db.Employees.Update(employee);
            }
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            logger.LogError(ex, "사원 정보 저장 중 동시성 충돌 발생: EmpId={EmpId}", employee.Id);
            throw new InvalidOperationException("다른 사용자가 해당 사원 정보를 이미 수정하였습니다. 최신 정보를 다시 조회해 주세요.", ex);
        }
    }

    public async Task SoftDeleteEmployeeAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        // EF Core 10 ExecuteUpdateAsync로 메모리 로드 없이 즉시 논리삭제
        await db.Employees
            .Where(e => e.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(e => e.IsDeleted, true)
                .SetProperty(e => e.DeletedAt, DateTime.UtcNow));
    }

    public async Task HardDeleteEmployeeAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        // EF Core 10 ExecuteDeleteAsync 물리삭제
        await db.Employees
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .Where(e => e.Id == id)
            .ExecuteDeleteAsync();
    }

    public async Task<int> BulkUpdateDepartmentAsync(IEnumerable<int> employeeIds, int newDeptId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var idList = employeeIds.ToList();
        return await db.Employees
            .Where(e => idList.Contains(e.Id))
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.DeptId, newDeptId));
    }

    public async Task<int> BulkUpdateSalaryAsync(int deptId, decimal percentage)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        decimal multiplier = 1 + (percentage / 100m);
        return await db.Employees
            .Where(e => e.DeptId == deptId && e.StatusCode == EmpStatuses.Active)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.Salary, e => Math.Round(e.Salary * multiplier, 0)));
    }

    public async Task<int> BulkUpdateStatusAsync(IEnumerable<int> employeeIds, string newStatusCode)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var idList = employeeIds.ToList();
        return await db.Employees
            .Where(e => idList.Contains(e.Id))
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.StatusCode, newStatusCode));
    }
}
