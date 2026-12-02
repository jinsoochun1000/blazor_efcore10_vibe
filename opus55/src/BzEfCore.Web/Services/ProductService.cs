using BzEfCore.Web.Domain.Constants;
using BzEfCore.Web.Domain.Entities;
using BzEfCore.Web.Infrastructure.Data;
using BzEfCore.Web.Services.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BzEfCore.Web.Services;

public record ProductFilterDto : GridQueryRequest
{
    public int? CategoryId { get; init; }
    public string? Tag { get; init; }
    public string? Manufacturer { get; init; }
    public bool? LowStockOnly { get; init; }
    public bool? ActiveOnly { get; init; } = true;
    public bool IncludeDeleted { get; init; }
}

public interface IProductService
{
    Task<PagedResult<Product>> GetProductsAsync(ProductFilterDto filter);
    Task<Product?> GetProductByIdAsync(int id, bool includeDeleted = false);
    Task SaveProductAsync(Product product);
    Task SoftDeleteProductAsync(int id);
    Task<int> BulkAdjustStockAsync(int categoryId, int deltaQty);
    Task<int> BulkUpdatePriceAsync(int categoryId, decimal percentage);
    Task<List<ProductCategory>> GetCategoriesAsync();
    Task<List<string>> GetAllTagsAsync();
    Task<List<string>> GetAllManufacturersAsync();
}

public sealed class ProductService(
    IDbContextFactory<AppDbContext> dbFactory,
    ILogger<ProductService> logger) : IProductService
{
    public async Task<PagedResult<Product>> GetProductsAsync(ProductFilterDto filter)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var query = db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .AsQueryable();

        if (filter.IncludeDeleted)
        {
            query = query.IgnoreQueryFilters([QueryFilterNames.SoftDelete]);
        }

        if (filter.ActiveOnly == true)
        {
            query = query.Where(p => p.IsActive);
        }

        if (filter.CategoryId.HasValue && filter.CategoryId.Value > 0)
        {
            query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
        }

        // 안전재고 부족 품목 필터
        if (filter.LowStockOnly == true)
        {
            query = query.Where(p => p.StockQty <= p.SafetyStock);
        }

        // EF Core 10: JSON 객체 Spec 컬럼 속성 검색
        if (!string.IsNullOrWhiteSpace(filter.Manufacturer))
        {
            query = query.Where(p => p.Spec.Manufacturer == filter.Manufacturer);
        }

        // EF Core 10: Primitive Collection (Tags) 내 원소 존재 검색
        if (!string.IsNullOrWhiteSpace(filter.Tag))
        {
            query = query.Where(p => p.Tags.Contains(filter.Tag));
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var search = filter.SearchText.Trim();
            query = query.Where(p =>
                p.ProductName.Contains(search) ||
                p.ProductCode.Contains(search) ||
                p.Spec.Model.Contains(search) ||
                p.Spec.Manufacturer.Contains(search));
        }

        int totalCount = await query.CountAsync();

        query = filter.SortBy switch
        {
            nameof(Product.ProductCode) => filter.SortDescending ? query.OrderByDescending(p => p.ProductCode) : query.OrderBy(p => p.ProductCode),
            nameof(Product.ProductName) => filter.SortDescending ? query.OrderByDescending(p => p.ProductName) : query.OrderBy(p => p.ProductName),
            nameof(Product.UnitPrice) => filter.SortDescending ? query.OrderByDescending(p => p.UnitPrice) : query.OrderBy(p => p.UnitPrice),
            nameof(Product.StockQty) => filter.SortDescending ? query.OrderByDescending(p => p.StockQty) : query.OrderBy(p => p.StockQty),
            _ => query.OrderBy(p => p.CategoryId).ThenBy(p => p.ProductName)
        };

        var items = await query
            .Skip(filter.Page * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Product>(items, totalCount);
    }

    public async Task<Product?> GetProductByIdAsync(int id, bool includeDeleted = false)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var query = db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .AsQueryable();

        if (includeDeleted)
        {
            query = query.IgnoreQueryFilters([QueryFilterNames.SoftDelete]);
        }

        return await query.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task SaveProductAsync(Product product)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        try
        {
            if (product.Id == 0)
            {
                db.Products.Add(product);
            }
            else
            {
                db.Products.Update(product);
            }
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            logger.LogError(ex, "상품 저장 중 동시성 충돌 발생: ProductId={Id}", product.Id);
            throw new InvalidOperationException("다른 사용자가 이미 상품 정보를 수정했습니다.", ex);
        }
    }

    public async Task SoftDeleteProductAsync(int id)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.Products
            .Where(p => p.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.IsDeleted, true)
                .SetProperty(p => p.DeletedAt, DateTime.UtcNow));
    }

    public async Task<int> BulkAdjustStockAsync(int categoryId, int deltaQty)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        // ExecuteUpdateAsync로 안전재고 이상인 경우 재고 조정
        return await db.Products
            .Where(p => p.CategoryId == categoryId && p.IsActive)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.StockQty, p => Math.Max(0, p.StockQty + deltaQty)));
    }

    public async Task<int> BulkUpdatePriceAsync(int categoryId, decimal percentage)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        decimal multiplier = 1 + (percentage / 100m);
        return await db.Products
            .Where(p => p.CategoryId == categoryId && p.IsActive)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.UnitPrice, p => Math.Round(p.UnitPrice * multiplier, 0)));
    }

    public async Task<List<ProductCategory>> GetCategoriesAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.ProductCategories
            .AsNoTracking()
            .Where(c => c.IsUse)
            .OrderBy(c => c.SortOrder)
            .ToListAsync();
    }

    public async Task<List<string>> GetAllTagsAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        // EF Core 10: SelectMany로 Tags 전개 후 고유 목록
        var tags = await db.Products
            .AsNoTracking()
            .SelectMany(p => p.Tags)
            .Distinct()
            .ToListAsync();

        return tags.OrderBy(t => t).ToList();
    }

    public async Task<List<string>> GetAllManufacturersAsync()
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var makers = await db.Products
            .AsNoTracking()
            .Where(p => p.Spec.Manufacturer != null)
            .Select(p => p.Spec.Manufacturer!)
            .Distinct()
            .ToListAsync();

        return makers.OrderBy(m => m).ToList();
    }
}
