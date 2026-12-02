using CleanBlazorEfCore.Application.Common;
using CleanBlazorEfCore.Application.DTOs.Products;
using CleanBlazorEfCore.Domain.Enums;

namespace CleanBlazorEfCore.Application.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetPagedProductsAsync(ProductFilterDto filter, CancellationToken cancellationToken = default);
    Task<ProductDto?> GetProductByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateProductAsync(ProductCreateDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateProductAsync(ProductUpdateDto dto, CancellationToken cancellationToken = default);
    
    // EF Core 10 ExecuteDeleteAsync 활용 단건 삭제
    Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken = default);
    
    // EF Core 10 ExecuteDeleteAsync 활용 다건 일괄 삭제
    Task<int> BulkDeleteProductsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);

    // EF Core 10 ExecuteUpdateAsync 활용 일괄 상태 변경
    Task<int> BulkUpdateStatusAsync(IEnumerable<int> ids, ProductStatus newStatus, CancellationToken cancellationToken = default);
}
