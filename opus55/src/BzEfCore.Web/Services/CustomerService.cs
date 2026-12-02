using BzEfCore.Web.Domain.Constants;
using BzEfCore.Web.Domain.Entities;
using BzEfCore.Web.Domain.ValueObjects;
using BzEfCore.Web.Infrastructure.Data;
using BzEfCore.Web.Services.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BzEfCore.Web.Services;

public record CustomerFilterDto : GridQueryRequest
{
    public string? TypeCode { get; init; }
    public string? GradeCode { get; init; }
    public string? RegionCode { get; init; }
    public bool IncludeDeleted { get; init; }
}

public interface ICustomerService
{
    Task<PagedResult<Customer>> GetCustomersAsync(CustomerFilterDto filter);
    Task<Customer?> GetCustomerByIdAsync(int id, bool includeDeleted = false);
    Task SaveCustomerAsync(Customer customer);
    Task SoftDeleteCustomerAsync(int id);
    Task HardDeleteCustomerAsync(int id);
    Task<int> BulkUpdateGradeAsync(IEnumerable<int> customerIds, string newGradeCode);
}

public sealed class CustomerService(
    IDbContextFactory<AppDbContext> dbFactory,
    ILogger<CustomerService> logger) : ICustomerService
{
    public async Task<PagedResult<Customer>> GetCustomersAsync(CustomerFilterDto filter)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var query = db.Customers
            .AsNoTracking()
            .AsQueryable();

        if (filter.IncludeDeleted)
        {
            query = query.IgnoreQueryFilters([QueryFilterNames.SoftDelete]);
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var search = filter.SearchText.Trim();
            // 고객명, 고객코드, 사업자번호, 대표자, 주소, 또는 JSON 담당자명 검색
            query = query.Where(c =>
                c.CustomerName.Contains(search) ||
                c.CustomerCode.Contains(search) ||
                (c.BizRegNo != null && c.BizRegNo.Contains(search)) ||
                (c.CeoName != null && c.CeoName.Contains(search)) ||
                c.Address.Address1.Contains(search) ||
                // EF Core 10: JSON ComplexCollection 내부 속성 검색 지원
                c.Contacts.Any(ct => ct.Name.Contains(search) || (ct.Phone != null && ct.Phone.Contains(search))));
        }

        if (!string.IsNullOrWhiteSpace(filter.TypeCode))
        {
            query = query.Where(c => c.TypeCode == filter.TypeCode);
        }

        if (!string.IsNullOrWhiteSpace(filter.GradeCode))
        {
            query = query.Where(c => c.GradeCode == filter.GradeCode);
        }

        if (!string.IsNullOrWhiteSpace(filter.RegionCode))
        {
            query = query.Where(c => c.RegionCode == filter.RegionCode);
        }

        int totalCount = await query.CountAsync();

        query = filter.SortBy switch
        {
            nameof(Customer.CustomerCode) => filter.SortDescending ? query.OrderByDescending(c => c.CustomerCode) : query.OrderBy(c => c.CustomerCode),
            nameof(Customer.CustomerName) => filter.SortDescending ? query.OrderByDescending(c => c.CustomerName) : query.OrderBy(c => c.CustomerName),
            nameof(Customer.GradeCode) => filter.SortDescending ? query.OrderByDescending(c => c.GradeCode) : query.OrderBy(c => c.GradeCode),
            nameof(Customer.CreditLimit) => filter.SortDescending ? query.OrderByDescending(c => c.CreditLimit) : query.OrderBy(c => c.CreditLimit),
            _ => query.OrderBy(c => c.CustomerCode)
        };

        var items = await query
            .Skip(filter.Page * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Customer>(items, totalCount);
    }

    public async Task<Customer?> GetCustomerByIdAsync(int id, bool includeDeleted = false)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var query = db.Customers
            .AsNoTracking()
            .AsQueryable();

        if (includeDeleted)
        {
            query = query.IgnoreQueryFilters([QueryFilterNames.SoftDelete]);
        }

        return await query.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task SaveCustomerAsync(Customer customer)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        try
        {
            if (customer.Id == 0)
            {
                db.Customers.Add(customer);
            }
            else
            {
                db.Customers.Update(customer);
            }
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            logger.LogError(ex, "고객사 수정 중 동시성 충돌 발생: CustomerId={Id}", customer.Id);
            throw new InvalidOperationException("다른 사용자가 이미 고객사 정보를 변경했습니다. 새로고침 후 다시 시도해 주세요.", ex);
        }
    }

    public async Task SoftDeleteCustomerAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.Customers
            .Where(c => c.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.IsDeleted, true)
                .SetProperty(c => c.DeletedAt, DateTime.UtcNow));
    }

    public async Task HardDeleteCustomerAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.Customers
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .Where(c => c.Id == id)
            .ExecuteDeleteAsync();
    }

    public async Task<int> BulkUpdateGradeAsync(IEnumerable<int> customerIds, string newGradeCode)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var idList = customerIds.ToList();
        return await db.Customers
            .Where(c => idList.Contains(c.Id))
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.GradeCode, newGradeCode));
    }
}
