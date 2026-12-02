using CleanBlazorEfCore.Application.DTOs.Categories;

namespace CleanBlazorEfCore.Application.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllCategoriesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CategoryOptionDto>> GetCategoryOptionsAsync(CancellationToken cancellationToken = default);
    Task<CategoryDto?> GetCategoryByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateCategoryAsync(CategoryCreateOrUpdateDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateCategoryAsync(CategoryCreateOrUpdateDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteCategoryAsync(int id, CancellationToken cancellationToken = default);
}
