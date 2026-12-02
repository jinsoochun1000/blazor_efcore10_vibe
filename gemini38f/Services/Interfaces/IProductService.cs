using BlazorEfCoreTutorial.Services.DTOs;

namespace BlazorEfCoreTutorial.Services.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetProductsAsync(GridDataRequest request, CancellationToken ct = default);
    Task<ProductDto?> GetProductByIdAsync(long id, CancellationToken ct = default);
    Task<ProductDto> CreateProductAsync(ProductCreateUpdateDto dto, CancellationToken ct = default);
    Task<ProductDto> UpdateProductAsync(long id, ProductCreateUpdateDto dto, byte[] rowVersion, CancellationToken ct = default);
    Task<bool> DeleteProductAsync(long id, CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ProductDto>> GetActiveProductsForOrderAsync(CancellationToken ct = default);
}
