using System.Data;
using BzEfCore.Web.Domain.Entities;
using BzEfCore.Web.Domain.ValueObjects;
using BzEfCore.Web.Infrastructure.Data;
using BzEfCore.Web.Services.Common;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BzEfCore.Web.Services;

public record OrderFilterDto : GridQueryRequest
{
    public string? StatusCode { get; init; }
    public string? PayMethodCode { get; init; }
    public DateTime? FromDate { get; init; }
    public DateTime? ToDate { get; init; }
    public int? CustomerId { get; init; }
    public int? EmpId { get; init; }
}

public record MonthlySalesDto
{
    public string YearMonth { get; init; } = string.Empty;
    public int OrderCount { get; init; }
    public decimal TotalSales { get; init; }
}

public record CategorySalesDto
{
    public string CategoryName { get; init; } = string.Empty;
    public int ItemCount { get; init; }
    public decimal TotalSales { get; init; }
}

public interface IOrderService
{
    Task<PagedResult<Order>> GetOrdersAsync(OrderFilterDto filter);
    Task<Order?> GetOrderByIdAsync(int id);
    Task<Order> CreateOrderAsync(Order order, List<OrderItem> items);
    Task UpdateOrderStatusAsync(int orderId, string newStatusCode);
    Task<int> BulkUpdateOrderStatusAsync(IEnumerable<int> orderIds, string newStatusCode);
    // Dapper 를 활용한 고성능 통계 집계 쿼리 (rules.md 보조 수단 활용 실증)
    Task<List<MonthlySalesDto>> GetMonthlySalesStatsAsync(int year);
    Task<List<CategorySalesDto>> GetCategorySalesStatsAsync();
}

public sealed class OrderService(
    IDbContextFactory<AppDbContext> dbFactory,
    ILogger<OrderService> logger) : IOrderService
{
    public async Task<PagedResult<Order>> GetOrdersAsync(OrderFilterDto filter)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var query = db.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Employee)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.StatusCode))
        {
            query = query.Where(o => o.StatusCode == filter.StatusCode);
        }

        if (!string.IsNullOrWhiteSpace(filter.PayMethodCode))
        {
            query = query.Where(o => o.PayMethodCode == filter.PayMethodCode);
        }

        if (filter.FromDate.HasValue)
        {
            query = query.Where(o => o.OrderDate >= filter.FromDate.Value);
        }

        if (filter.ToDate.HasValue)
        {
            query = query.Where(o => o.OrderDate <= filter.ToDate.Value);
        }

        if (filter.CustomerId.HasValue && filter.CustomerId.Value > 0)
        {
            query = query.Where(o => o.CustomerId == filter.CustomerId.Value);
        }

        if (filter.EmpId.HasValue && filter.EmpId.Value > 0)
        {
            query = query.Where(o => o.EmpId == filter.EmpId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var search = filter.SearchText.Trim();
            query = query.Where(o =>
                o.OrderNo.Contains(search) ||
                o.Customer.CustomerName.Contains(search) ||
                o.Employee.EmpName.Contains(search) ||
                (o.Memo != null && o.Memo.Contains(search)));
        }

        int totalCount = await query.CountAsync();

        query = filter.SortBy switch
        {
            nameof(Order.OrderNo) => filter.SortDescending ? query.OrderByDescending(o => o.OrderNo) : query.OrderBy(o => o.OrderNo),
            nameof(Order.OrderDate) => filter.SortDescending ? query.OrderByDescending(o => o.OrderDate) : query.OrderBy(o => o.OrderDate),
            nameof(Order.TotalAmount) => filter.SortDescending ? query.OrderByDescending(o => o.TotalAmount) : query.OrderBy(o => o.TotalAmount),
            _ => query.OrderByDescending(o => o.OrderDate)
        };

        var items = await query
            .Skip(filter.Page * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Order>(items, totalCount);
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Employee)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<Order> CreateOrderAsync(Order order, List<OrderItem> items)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            order.Items = items;
            order.TotalAmount = items.Sum(i => i.Qty * i.UnitPrice);

            db.Orders.Add(order);
            await db.SaveChangesAsync();

            // 출고 재고 차감 (ExecuteUpdateAsync)
            foreach (var item in items)
            {
                await db.Products
                    .Where(p => p.Id == item.ProductId)
                    .ExecuteUpdateAsync(s => s.SetProperty(p => p.StockQty, p => Math.Max(0, p.StockQty - item.Qty)));
            }

            await tx.CommitAsync();
            return order;
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            logger.LogError(ex, "주문 생성 트랜잭션 실패");
            throw;
        }
    }

    public async Task UpdateOrderStatusAsync(int orderId, string newStatusCode)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.Orders
            .Where(o => o.Id == orderId)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.StatusCode, newStatusCode));
    }

    public async Task<int> BulkUpdateOrderStatusAsync(IEnumerable<int> orderIds, string newStatusCode)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var idList = orderIds.ToList();
        return await db.Orders
            .Where(o => idList.Contains(o.Id))
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.StatusCode, newStatusCode));
    }

    /// <summary>
    /// Dapper 기반 특수 집계 쿼리: EF Core DbConnection 을 공유하여 초고속 월별 매출 집계
    /// </summary>
    public async Task<List<MonthlySalesDto>> GetMonthlySalesStatsAsync(int year)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open)
        {
            await conn.OpenAsync();
        }

        const string sql = """
            SELECT 
                FORMAT(OrderDate, 'yyyy-MM') AS YearMonth,
                COUNT(1) AS OrderCount,
                ISNULL(SUM(TotalAmount), 0) AS TotalSales
            FROM TB_ORDER
            WHERE YEAR(OrderDate) = @Year AND StatusCode <> 'CANCELED'
            GROUP BY FORMAT(OrderDate, 'yyyy-MM')
            ORDER BY YearMonth ASC;
            """;

        var result = await conn.QueryAsync<MonthlySalesDto>(sql, new { Year = year });
        return result.AsList();
    }

    /// <summary>
    /// Dapper 기반 카테고리별 누적 매출 집계 (PERSISTED 계산 열 TB_ORDER_ITEM.Amount 활용)
    /// </summary>
    public async Task<List<CategorySalesDto>> GetCategorySalesStatsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var conn = db.Database.GetDbConnection();
        if (conn.State != ConnectionState.Open)
        {
            await conn.OpenAsync();
        }

        const string sql = """
            SELECT 
                c.CategoryName,
                SUM(i.Qty) AS ItemCount,
                ISNULL(SUM(i.Amount), 0) AS TotalSales
            FROM TB_ORDER_ITEM i
            INNER JOIN TB_ORDER o ON i.OrderId = o.Id
            INNER JOIN TB_PRODUCT p ON i.ProductId = p.Id
            INNER JOIN TB_PRODUCT_CATEGORY c ON p.CategoryId = c.Id
            WHERE o.StatusCode <> 'CANCELED'
            GROUP BY c.CategoryName
            ORDER BY TotalSales DESC;
            """;

        var result = await conn.QueryAsync<CategorySalesDto>(sql);
        return result.AsList();
    }
}
