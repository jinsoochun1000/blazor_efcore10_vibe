using CleanBlazorEfCore.Application.DTOs.Categories;
using CleanBlazorEfCore.Application.Interfaces;
using CleanBlazorEfCore.Domain.Entities;
using CleanBlazorEfCore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CleanBlazorEfCore.Infrastructure.Services;

public class CategoryService(
    IDbContextFactory<ApplicationDbContext> dbContextFactory,
    ILogger<CategoryService> logger) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllCategoriesAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Categories
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name,
                Description = c.Description,
                DisplayOrder = c.DisplayOrder,
                IsActive = c.IsActive,
                ProductCount = c.Products.Count,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CategoryOptionDto>> GetCategoryOptionsAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryOptionDto
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await context.Categories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Code = c.Code,
                Name = c.Name,
                Description = c.Description,
                DisplayOrder = c.DisplayOrder,
                IsActive = c.IsActive,
                ProductCount = c.Products.Count,
                CreatedAt = c.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> CreateCategoryAsync(CategoryCreateOrUpdateDto dto, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var exists = await context.Categories.AnyAsync(c => c.Code == dto.Code.Trim(), cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException($"이미 존재하는 카테고리 코드입니다: {dto.Code}");
        }

        var category = new Category
        {
            Code = dto.Code.Trim().ToUpperInvariant(),
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            DisplayOrder = dto.DisplayOrder,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await context.Categories.AddAsync(category, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        logger.LogInformation("카테고리 등록 완료: Id={Id}, Code={Code}", category.Id, category.Code);
        return category.Id;
    }

    public async Task<bool> UpdateCategoryAsync(CategoryCreateOrUpdateDto dto, CancellationToken cancellationToken = default)
    {
        if (!dto.Id.HasValue) return false;

        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var category = await context.Categories.FirstOrDefaultAsync(c => c.Id == dto.Id.Value, cancellationToken);
        if (category == null) return false;

        category.Name = dto.Name.Trim();
        category.Description = dto.Description?.Trim();
        category.DisplayOrder = dto.DisplayOrder;
        category.IsActive = dto.IsActive;

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("카테고리 수정 완료: Id={Id}", dto.Id);
        return true;
    }

    public async Task<bool> DeleteCategoryAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        // 연관된 상품 존재 여부 확인
        var hasProducts = await context.Products.AnyAsync(p => p.CategoryId == id, cancellationToken);
        if (hasProducts)
        {
            throw new InvalidOperationException("해당 카테고리에 속한 상품이 존재하여 삭제할 수 없습니다. 상품을 먼저 정리해 주십시오.");
        }

        var affected = await context.Categories
            .Where(c => c.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        logger.LogInformation("카테고리 삭제 완료: Id={Id}, 영향받은 행={Affected}", id, affected);
        return affected > 0;
    }
}
