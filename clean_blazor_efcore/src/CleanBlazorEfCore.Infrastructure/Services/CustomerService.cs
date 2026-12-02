using System.Security.Cryptography;
using System.Text;
using CleanBlazorEfCore.Application.Common;
using CleanBlazorEfCore.Application.DTOs.Customers;
using CleanBlazorEfCore.Application.Interfaces;
using CleanBlazorEfCore.Domain.Entities;
using CleanBlazorEfCore.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CleanBlazorEfCore.Infrastructure.Services;

/// <summary>
/// TB_CUST 고객 관리 서비스 구현체 (EF Core 10 전용)
/// </summary>
public class CustomerService(
    IDbContextFactory<ApplicationDbContext> dbContextFactory,
    ILogger<CustomerService> logger) : ICustomerService
{
    public async Task<PagedResult<CustomerDto>> GetPagedCustomersAsync(CustomerFilterDto filter, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        // 조회 전용 쿼리 AsNoTracking() 기본 적용
        var query = context.Customers
            .AsNoTracking()
            .AsQueryable();

        // 1. 검색어 필터링 (CUST_ID 또는 CUST_NM)
        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var search = filter.SearchText.Trim();
            query = query.Where(c => c.CustId.Contains(search) || c.CustNm.Contains(search));
        }

        // 2. 전체 카운트 계산
        var totalCount = await query.CountAsync(cancellationToken);

        // 3. 정렬 처리
        query = (filter.SortBy?.ToLowerInvariant(), filter.SortDescending) switch
        {
            ("custid", false) => query.OrderBy(c => c.CustId),
            ("custid", true) => query.OrderByDescending(c => c.CustId),
            ("custnm", false) => query.OrderBy(c => c.CustNm),
            ("custnm", true) => query.OrderByDescending(c => c.CustNm),
            (_, true) => query.OrderByDescending(c => c.CustId),
            _ => query.OrderBy(c => c.CustId)
        };

        // 4. 서버 사이드 페이징 및 DTO 프로젝션
        var pageSize = filter.PageSize <= 0 ? 10 : filter.PageSize;
        var pageIndex = Math.Max(0, filter.PageIndex);

        var items = await query
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .Select(c => new CustomerDto
            {
                CustId = c.CustId,
                CustNm = c.CustNm,
                PasswdHash = c.PasswdHash
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<CustomerDto>(items, totalCount, pageIndex, pageSize);
    }

    public async Task<CustomerDto?> GetCustomerByIdAsync(string custId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(custId)) return null;

        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Customers
            .AsNoTracking()
            .Where(c => c.CustId == custId)
            .Select(c => new CustomerDto
            {
                CustId = c.CustId,
                CustNm = c.CustNm,
                PasswdHash = c.PasswdHash
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsCustomerAsync(string custId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(custId)) return false;

        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Customers
            .AsNoTracking()
            .AnyAsync(c => c.CustId == custId.Trim(), cancellationToken);
    }

    public async Task<string> CreateCustomerAsync(CustomerCreateDto dto, CancellationToken cancellationToken = default)
    {
        var custId = dto.CustId.Trim();
        var custNm = dto.CustNm.Trim();

        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        // ID 중복 사전 검사
        var exists = await context.Customers.AnyAsync(c => c.CustId == custId, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException($"이미 존재하는 고객 ID입니다: {custId}");
        }

        var customer = new Customer
        {
            CustId = custId,
            CustNm = custNm,
            PasswdHash = ComputeSha256Hash(dto.Password)
        };

        try
        {
            await context.Customers.AddAsync(customer, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("고객 신규 등록 완료: CUST_ID={CustId}, CUST_NM={CustNm}", customer.CustId, customer.CustNm);
            return customer.CustId;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
        {
            logger.LogError(ex, "기본 키 충돌 발생(CUST_ID 중복): {CustId}", custId);
            throw new InvalidOperationException("이미 등록된 고객 ID가 존재합니다.", ex);
        }
    }

    public async Task<bool> UpdateCustomerAsync(CustomerUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var custId = dto.CustId.Trim();
        var custNm = dto.CustNm.Trim();

        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        // 새 비밀번호가 입력된 경우 비밀번호 해시까지 함께 업데이트
        if (!string.IsNullOrWhiteSpace(dto.NewPassword))
        {
            var newHash = ComputeSha256Hash(dto.NewPassword);

            // EF Core 10 ExecuteUpdateAsync 활용 메모리 로드 없는 고속 업데이트
            var affected = await context.Customers
                .Where(c => c.CustId == custId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(c => c.CustNm, custNm)
                    .SetProperty(c => c.PasswdHash, newHash),
                    cancellationToken);

            logger.LogInformation("고객 정보(비밀번호 포함) 수정 완료: CUST_ID={CustId}, 영향받은 행={Affected}", custId, affected);
            return affected > 0;
        }
        else
        {
            // 고객명만 업데이트
            var affected = await context.Customers
                .Where(c => c.CustId == custId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(c => c.CustNm, custNm),
                    cancellationToken);

            logger.LogInformation("고객명 수정 완료: CUST_ID={CustId}, 영향받은 행={Affected}", custId, affected);
            return affected > 0;
        }
    }

    /// <summary>
    /// EF Core 10 ExecuteDeleteAsync 활용 메모리 적재 없는 고속 단건 삭제
    /// </summary>
    public async Task<bool> DeleteCustomerAsync(string custId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(custId)) return false;

        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var affected = await context.Customers
            .Where(c => c.CustId == custId)
            .ExecuteDeleteAsync(cancellationToken);

        logger.LogInformation("고객 단건 삭제 실행: CUST_ID={CustId}, 영향받은 행={Affected}", custId, affected);
        return affected > 0;
    }

    /// <summary>
    /// EF Core 10 ExecuteDeleteAsync 활용 다건 일괄 삭제
    /// </summary>
    public async Task<int> BulkDeleteCustomersAsync(IEnumerable<string> custIds, CancellationToken cancellationToken = default)
    {
        var idList = custIds.Where(id => !string.IsNullOrWhiteSpace(id)).ToList();
        if (idList.Count == 0) return 0;

        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var affected = await context.Customers
            .Where(c => idList.Contains(c.CustId))
            .ExecuteDeleteAsync(cancellationToken);

        logger.LogInformation("고객 다건 일괄 삭제 실행: 대상건수={Count}, 영향받은 행={Affected}", idList.Count, affected);
        return affected;
    }

    /// <summary>
    /// 비밀번호 SHA256 해시 생성
    /// </summary>
    private static string ComputeSha256Hash(string rawData)
    {
        if (string.IsNullOrEmpty(rawData)) return string.Empty;

        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawData));
        var builder = new StringBuilder();
        foreach (var b in bytes)
        {
            builder.Append(b.ToString("x2"));
        }
        return builder.ToString();
    }
}
