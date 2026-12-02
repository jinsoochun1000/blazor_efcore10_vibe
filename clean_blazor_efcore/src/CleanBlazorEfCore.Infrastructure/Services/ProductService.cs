using CleanBlazorEfCore.Application.Common;
using CleanBlazorEfCore.Application.DTOs.Products;
using CleanBlazorEfCore.Application.Interfaces;
using CleanBlazorEfCore.Domain.Entities;
using CleanBlazorEfCore.Domain.Enums;
using CleanBlazorEfCore.Domain.ValueObjects;
using CleanBlazorEfCore.Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CleanBlazorEfCore.Infrastructure.Services;

public class ProductService(
    IDbContextFactory<ApplicationDbContext> dbContextFactory,
    ILogger<ProductService> logger) : IProductService
{
    public async Task<PagedResult<ProductDto>> GetPagedProductsAsync(ProductFilterDto filter, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        // 조회 전용 쿼리 AsNoTracking() 기본 적용
        var query = context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .AsQueryable();

        // 1. 검색어 필터링 (SKU 또는 상품명)
        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var search = filter.SearchText.Trim();
            query = query.Where(p => p.Sku.Contains(search) || p.Name.Contains(search));
        }

        // 2. 카테고리 필터링
        if (filter.CategoryId.HasValue && filter.CategoryId.Value > 0)
        {
            query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
        }

        // 3. 상태 필터링
        if (filter.Status.HasValue)
        {
            query = query.Where(p => p.Status == filter.Status.Value);
        }

        // 4. 전체 카운트 계산
        var totalCount = await query.CountAsync(cancellationToken);

        // 5. 정렬 처리
        query = (filter.SortBy?.ToLowerInvariant(), filter.SortDescending) switch
        {
            ("sku", false) => query.OrderBy(p => p.Sku),
            ("sku", true) => query.OrderByDescending(p => p.Sku),
            ("name", false) => query.OrderBy(p => p.Name),
            ("name", true) => query.OrderByDescending(p => p.Name),
            ("unitprice", false) => query.OrderBy(p => p.Pricing.UnitPrice),
            ("unitprice", true) => query.OrderByDescending(p => p.Pricing.UnitPrice),
            ("stockquantity", false) => query.OrderBy(p => p.StockQuantity),
            ("stockquantity", true) => query.OrderByDescending(p => p.StockQuantity),
            ("status", false) => query.OrderBy(p => p.Status),
            ("status", true) => query.OrderByDescending(p => p.Status),
            ("categoryname", false) => query.OrderBy(p => p.Category != null ? p.Category.Name : string.Empty),
            ("categoryname", true) => query.OrderByDescending(p => p.Category != null ? p.Category.Name : string.Empty),
            (_, true) => query.OrderByDescending(p => p.Id),
            _ => query.OrderBy(p => p.Id)
        };

        // 6. 서버 사이드 페이징 및 DTO 프로젝션
        var pageSize = filter.PageSize <= 0 ? 10 : filter.PageSize;
        var pageIndex = Math.Max(0, filter.PageIndex);

        var items = await query
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Sku = p.Sku,
                Name = p.Name,
                Description = p.Description,
                UnitPrice = p.Pricing.UnitPrice,
                CostPrice = p.Pricing.CostPrice,
                DiscountRate = p.Pricing.DiscountRate,
                FinalPrice = p.Pricing.UnitPrice * (1.0m - (p.Pricing.DiscountRate / 100.0m)),
                StockQuantity = p.StockQuantity,
                Status = p.Status,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.Name : string.Empty,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                RowVersion = p.RowVersion
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductDto>(items, totalCount, pageIndex, pageSize);
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.Id == id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Sku = p.Sku,
                Name = p.Name,
                Description = p.Description,
                UnitPrice = p.Pricing.UnitPrice,
                CostPrice = p.Pricing.CostPrice,
                DiscountRate = p.Pricing.DiscountRate,
                FinalPrice = p.Pricing.UnitPrice * (1.0m - (p.Pricing.DiscountRate / 100.0m)),
                StockQuantity = p.StockQuantity,
                Status = p.Status,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.Name : string.Empty,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                RowVersion = p.RowVersion
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> CreateProductAsync(ProductCreateDto dto, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        // SKU 중복 검사
        var exists = await context.Products.AnyAsync(p => p.Sku == dto.Sku.Trim(), cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException($"이미 등록된 SKU 코드입니다: {dto.Sku}");
        }

        var product = new Product
        {
            Sku = dto.Sku.Trim().ToUpperInvariant(),
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            Pricing = new ProductPricing(dto.UnitPrice, dto.CostPrice, dto.DiscountRate),
            StockQuantity = dto.StockQuantity,
            Status = dto.Status,
            CategoryId = dto.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            await context.Products.AddAsync(product, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            logger.LogInformation("새 상품 등록 완료: Id={Id}, SKU={Sku}", product.Id, product.Sku);
            return product.Id;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 2601)
        {
            logger.LogError(ex, "고유 인덱스 충돌 발생(SKU 중복): {Sku}", dto.Sku);
            throw new InvalidOperationException("중복된 SKU 코드가 존재합니다.", ex);
        }
    }

    public async Task<bool> UpdateProductAsync(ProductUpdateDto dto, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == dto.Id, cancellationToken);
        if (product == null)
        {
            logger.LogWarning("수정할 상품을 찾을 수 없습니다: Id={Id}", dto.Id);
            return false;
        }

        // 낙관적 동시성 토큰 검증
        if (dto.RowVersion != null && product.RowVersion != null)
        {
            context.Entry(product).Property(p => p.RowVersion).OriginalValue = dto.RowVersion;
        }

        product.Name = dto.Name.Trim();
        product.Description = dto.Description?.Trim();
        product.Pricing = new ProductPricing(dto.UnitPrice, dto.CostPrice, dto.DiscountRate);
        product.StockQuantity = dto.StockQuantity;
        product.Status = dto.Status;
        product.CategoryId = dto.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            logger.LogInformation("상품 수정 완료: Id={Id}", dto.Id);
            return true;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            logger.LogError(ex, "동시성 충돌 발생: 다른 사용자가 상품 정보를 이미 수정했습니다. Id={Id}", dto.Id);
            throw new InvalidOperationException("다른 사용자가 이미 데이터를 수정하였습니다. 화면을 새로고침한 후 다시 시도해 주십시오.", ex);
        }
    }

    /// <summary>
    /// EF Core 10 ExecuteDeleteAsync 활용 메모리 적재 없는 고속 단건 삭제
    /// </summary>
    public async Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var affected = await context.Products
            .Where(p => p.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        logger.LogInformation("상품 단건 삭제 실행: Id={Id}, 영향받은 행={Affected}", id, affected);
        return affected > 0;
    }

    /// <summary>
    /// EF Core 10 ExecuteDeleteAsync 활용 다건 일괄 삭제
    /// </summary>
    public async Task<int> BulkDeleteProductsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        var idList = ids.ToList();
        if (idList.Count == 0) return 0;

        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var affected = await context.Products
            .Where(p => idList.Contains(p.Id))
            .ExecuteDeleteAsync(cancellationToken);

        logger.LogInformation("상품 다건 일괄 삭제 실행: 건수={Count}, 영향받은 행={Affected}", idList.Count, affected);
        return affected;
    }

    /// <summary>
    /// EF Core 10 ExecuteUpdateAsync 활용 메모리 로드 없는 일괄 상태 업데이트
    /// </summary>
    public async Task<int> BulkUpdateStatusAsync(IEnumerable<int> ids, ProductStatus newStatus, CancellationToken cancellationToken = default)
    {
        var idList = ids.ToList();
        if (idList.Count == 0) return 0;

        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var affected = await context.Products
            .Where(p => idList.Contains(p.Id))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(p => p.Status, newStatus)
                .SetProperty(p => p.UpdatedAt, DateTime.UtcNow),
                cancellationToken);

        logger.LogInformation("상품 상태 일괄 변경 실행: 건수={Count}, 새 상태={Status}, 영향받은 행={Affected}", idList.Count, newStatus, affected);
        return affected;
    }
}
