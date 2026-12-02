using BlazorEfCoreTutorial.Domain.Entities;
using BlazorEfCoreTutorial.Domain.Enums;
using BlazorEfCoreTutorial.Infrastructure.Data;
using BlazorEfCoreTutorial.Services.DTOs;
using BlazorEfCoreTutorial.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlazorEfCoreTutorial.Services.Implementations;

/// <summary>
/// 상품 비즈니스 서비스 구현체
/// IDbContextFactory<AppDbContext>를 통한 메서드 단위의 DbContext 생명주기 관리
/// </summary>
public class ProductService(
    IDbContextFactory<AppDbContext> contextFactory,
    ILogger<ProductService> logger) : IProductService
{
    public async Task<PagedResult<ProductDto>> GetProductsAsync(GridDataRequest request, CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        var query = context.Products.AsNoTracking().AsQueryable();

        // 검색어 필터링
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Code.Contains(term) || p.Category.Contains(term));
        }

        // 카테고리 필터링
        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            query = query.Where(p => p.Category == request.Category);
        }

        // 상태 필터링
        if (request.Status.HasValue && request.Status.Value > 0)
        {
            var statusEnum = (ProductStatus)request.Status.Value;
            query = query.Where(p => p.Status == statusEnum);
        }

        // 전체 건수 조회
        var totalCount = await query.CountAsync(ct);

        // 정렬 처리 (ServerData 동적 정렬)
        query = request.SortLabel switch
        {
            nameof(ProductDto.Code) => request.SortDescending ? query.OrderByDescending(p => p.Code) : query.OrderBy(p => p.Code),
            nameof(ProductDto.Name) => request.SortDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
            nameof(ProductDto.Price) => request.SortDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
            nameof(ProductDto.StockQuantity) => request.SortDescending ? query.OrderByDescending(p => p.StockQuantity) : query.OrderBy(p => p.StockQuantity),
            nameof(ProductDto.Category) => request.SortDescending ? query.OrderByDescending(p => p.Category) : query.OrderBy(p => p.Category),
            _ => query.OrderByDescending(p => p.Id)
        };

        // 서버 사이드 페이징
        var items = await query
            .Skip(request.PageIndex * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Code = p.Code,
                Name = p.Name,
                Category = p.Category,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                Status = p.Status,
                SupplierContactPerson = p.SupplierContact.ContactPerson,
                SupplierEmail = p.SupplierContact.Email,
                SupplierPhone = p.SupplierContact.Phone,
                Manufacturer = p.Attributes.Manufacturer,
                ModelName = p.Attributes.ModelName,
                WarrantyMonths = p.Attributes.WarrantyMonths,
                Tags = p.Attributes.Tags,
                Specs = p.Attributes.Specs,
                RowVersion = p.RowVersion,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .ToListAsync(ct);

        return new PagedResult<ProductDto>(items, totalCount);
    }

    public async Task<ProductDto?> GetProductByIdAsync(long id, CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        var p = await context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (p == null) return null;

        return new ProductDto
        {
            Id = p.Id,
            Code = p.Code,
            Name = p.Name,
            Category = p.Category,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            Status = p.Status,
            SupplierContactPerson = p.SupplierContact.ContactPerson,
            SupplierEmail = p.SupplierContact.Email,
            SupplierPhone = p.SupplierContact.Phone,
            Manufacturer = p.Attributes.Manufacturer,
            ModelName = p.Attributes.ModelName,
            WarrantyMonths = p.Attributes.WarrantyMonths,
            Tags = p.Attributes.Tags,
            Specs = p.Attributes.Specs,
            RowVersion = p.RowVersion,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        };
    }

    public async Task<ProductDto> CreateProductAsync(ProductCreateUpdateDto dto, CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        // 중복 코드 검사
        var exists = await context.Products.AnyAsync(p => p.Code == dto.Code, ct);
        if (exists)
        {
            throw new InvalidOperationException($"이미 존재하는 상품 코드입니다: {dto.Code}");
        }

        var tags = string.IsNullOrWhiteSpace(dto.TagsInput)
            ? []
            : dto.TagsInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

        var product = new Product
        {
            Code = dto.Code.Trim(),
            Name = dto.Name.Trim(),
            Category = dto.Category.Trim(),
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            Status = dto.Status,
            SupplierContact = new SupplierContact(
                dto.SupplierContactPerson.Trim(),
                dto.SupplierEmail.Trim(),
                dto.SupplierPhone.Trim()),
            Attributes = new ProductAttributes
            {
                Manufacturer = dto.Manufacturer.Trim(),
                ModelName = dto.ModelName.Trim(),
                WarrantyMonths = dto.WarrantyMonths,
                Tags = tags
            },
            CreatedAt = DateTime.UtcNow
        };

        await context.Products.AddAsync(product, ct);
        await context.SaveChangesAsync(ct);

        logger.LogInformation("신규 상품 등록 완료: ID={ProductId}, Code={ProductCode}", product.Id, product.Code);

        return await GetProductByIdAsync(product.Id, ct)
               ?? throw new InvalidOperationException("상품 생성 후 정보를 읽을 수 없습니다.");
    }

    public async Task<ProductDto> UpdateProductAsync(long id, ProductCreateUpdateDto dto, byte[] rowVersion, CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (product == null)
        {
            throw new KeyNotFoundException($"수정할 상품을 찾을 수 없습니다. (ID: {id})");
        }

        // 낙관적 동시성 제어: 전달받은 RowVersion을 OriginalValue에 설정
        if (rowVersion != null && rowVersion.Length > 0)
        {
            context.Entry(product).Property(p => p.RowVersion).OriginalValue = rowVersion;
        }

        var tags = string.IsNullOrWhiteSpace(dto.TagsInput)
            ? []
            : dto.TagsInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

        product.Name = dto.Name.Trim();
        product.Category = dto.Category.Trim();
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.Status = dto.Status;
        product.UpdatedAt = DateTime.UtcNow;

        // ComplexProperty 업데이트
        product.SupplierContact = new SupplierContact(
            dto.SupplierContactPerson.Trim(),
            dto.SupplierEmail.Trim(),
            dto.SupplierPhone.Trim());

        // JSON Column 업데이트
        product.Attributes.Manufacturer = dto.Manufacturer.Trim();
        product.Attributes.ModelName = dto.ModelName.Trim();
        product.Attributes.WarrantyMonths = dto.WarrantyMonths;
        product.Attributes.Tags = tags;

        try
        {
            await context.SaveChangesAsync(ct);
            logger.LogInformation("상품 수정 완료: ID={ProductId}, Name={ProductName}", product.Id, product.Name);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            logger.LogWarning(ex, "상품 동시성 충돌 발생: ID={ProductId}", id);
            throw new InvalidOperationException("다른 사용자가 이미 해당 데이터를 수정했습니다. 최신 정보를 다시 조회해 주십시오.", ex);
        }

        return await GetProductByIdAsync(product.Id, ct)
               ?? throw new InvalidOperationException("수정 후 상품 정보를 읽을 수 없습니다.");
    }

    public async Task<bool> DeleteProductAsync(long id, CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        // 연관 주문이 있는지 확인 (Restrict)
        var hasOrders = await context.OrderItems.AnyAsync(oi => oi.ProductId == id, ct);
        if (hasOrders)
        {
            throw new InvalidOperationException("이미 주문 내역에 포함된 상품은 삭제할 수 없습니다. 대신 '판매중지' 상태로 변경하세요.");
        }

        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (product == null) return false;

        context.Products.Remove(product);
        await context.SaveChangesAsync(ct);

        logger.LogInformation("상품 삭제 완료: ID={ProductId}", id);
        return true;
    }

    public async Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);
        return await context.Products
            .AsNoTracking()
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ProductDto>> GetActiveProductsForOrderAsync(CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);
        return await context.Products
            .AsNoTracking()
            .Where(p => p.Status == ProductStatus.Sale && p.StockQuantity > 0)
            .OrderBy(p => p.Name)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Code = p.Code,
                Name = p.Name,
                Category = p.Category,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                Status = p.Status
            })
            .ToListAsync(ct);
    }
}
