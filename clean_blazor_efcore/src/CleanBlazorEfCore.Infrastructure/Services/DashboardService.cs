using CleanBlazorEfCore.Application.DTOs.Dashboard;
using CleanBlazorEfCore.Application.Interfaces;
using CleanBlazorEfCore.Domain.Enums;
using CleanBlazorEfCore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanBlazorEfCore.Infrastructure.Services;

public class DashboardService(IDbContextFactory<ApplicationDbContext> dbContextFactory) : IDashboardService
{
    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var totalProducts = await context.Products.CountAsync(cancellationToken);
        var activeProducts = await context.Products.CountAsync(p => p.Status == ProductStatus.Active, cancellationToken);
        var outOfStockProducts = await context.Products.CountAsync(p => p.Status == ProductStatus.OutOfStock, cancellationToken);
        var totalCategories = await context.Categories.CountAsync(cancellationToken);
        var totalCustomers = await context.Customers.CountAsync(cancellationToken);

        var totalStockUnits = await context.Products.SumAsync(p => (int?)p.StockQuantity, cancellationToken) ?? 0;
        var totalInventoryValue = await context.Products
            .SumAsync(p => (decimal?)(p.Pricing.UnitPrice * p.StockQuantity), cancellationToken) ?? 0m;
        var avgPrice = totalProducts > 0 
            ? await context.Products.AverageAsync(p => p.Pricing.UnitPrice, cancellationToken) 
            : 0m;

        return new DashboardSummaryDto
        {
            TotalProducts = totalProducts,
            ActiveProducts = activeProducts,
            OutOfStockProducts = outOfStockProducts,
            TotalCategories = totalCategories,
            TotalCustomers = totalCustomers,
            TotalStockUnits = totalStockUnits,
            TotalInventoryValue = totalInventoryValue,
            AverageUnitPrice = Math.Round(avgPrice, 0)
        };
    }
}
