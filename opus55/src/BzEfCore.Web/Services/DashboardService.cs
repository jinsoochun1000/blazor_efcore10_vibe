using BzEfCore.Web.Domain.Constants;
using BzEfCore.Web.Domain.Entities;
using BzEfCore.Web.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BzEfCore.Web.Services;

public record DashboardKpiDto
{
    public int TotalEmployees { get; init; }
    public int ActiveEmployees { get; init; }
    public int TotalCustomers { get; init; }
    public int TotalProducts { get; init; }
    public int LowStockProducts { get; init; }
    public int TotalOrders { get; init; }
    public decimal TotalSalesAmount { get; init; }
    public int PendingOrders { get; init; }
}

public interface IDashboardService
{
    Task<DashboardKpiDto> GetKpisAsync();
    Task<List<Order>> GetRecentOrdersAsync(int count = 5);
}

public sealed class DashboardService(
    IDbContextFactory<AppDbContext> dbFactory,
    ILogger<DashboardService> logger) : IDashboardService
{
    public async Task<DashboardKpiDto> GetKpisAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        var empTotal = await db.Employees.CountAsync();
        var empActive = await db.Employees.CountAsync(e => e.StatusCode == EmpStatuses.Active);
        var custTotal = await db.Customers.CountAsync();
        var prodTotal = await db.Products.CountAsync();
        var lowStock = await db.Products.CountAsync(p => p.StockQty <= p.SafetyStock);
        var orderTotal = await db.Orders.CountAsync();
        var salesTotal = await db.Orders
            .Where(o => o.StatusCode != OrderStatuses.Canceled)
            .SumAsync(o => o.TotalAmount);
        var pendingOrders = await db.Orders.CountAsync(o => o.StatusCode == OrderStatuses.Received || o.StatusCode == OrderStatuses.Confirmed);

        return new DashboardKpiDto
        {
            TotalEmployees = empTotal,
            ActiveEmployees = empActive,
            TotalCustomers = custTotal,
            TotalProducts = prodTotal,
            LowStockProducts = lowStock,
            TotalOrders = orderTotal,
            TotalSalesAmount = salesTotal,
            PendingOrders = pendingOrders
        };
    }

    public async Task<List<Order>> GetRecentOrdersAsync(int count = 5)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .Include(o => o.Employee)
            .OrderByDescending(o => o.OrderDate)
            .Take(count)
            .ToListAsync();
    }
}
