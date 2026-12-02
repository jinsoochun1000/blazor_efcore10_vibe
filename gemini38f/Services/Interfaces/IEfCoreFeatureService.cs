using BlazorEfCoreTutorial.Domain.Enums;
using BlazorEfCoreTutorial.Services.DTOs;

namespace BlazorEfCoreTutorial.Services.Interfaces;

public interface IEfCoreFeatureService
{
    // 1. EF Core 10 ExecuteUpdateAsync (대량 업데이트 / 인메모리 로딩 없음)
    Task<BulkOperationResult> BulkUpdatePriceByCategoryAsync(string category, decimal discountPercent, CancellationToken ct = default);
    Task<BulkOperationResult> BulkUpdateStatusAsync(ProductStatus fromStatus, ProductStatus toStatus, CancellationToken ct = default);

    // 2. EF Core 10 ExecuteDeleteAsync (대량 삭제 / 인메모리 로딩 없음)
    Task<BulkOperationResult> BulkDeleteSuspendedProductsAsync(CancellationToken ct = default);
    Task<BulkOperationResult> BulkDeleteAuditLogsAsync(int olderThanDays, CancellationToken ct = default);

    // 3. EF Core 10 JSON Column 쿼리 (ToJson() 매핑 검색)
    Task<IReadOnlyList<ProductDto>> SearchProductsByJsonTagAsync(string tag, CancellationToken ct = default);
    Task<IReadOnlyList<ProductDto>> SearchProductsByJsonWarrantyAsync(int minWarrantyMonths, CancellationToken ct = default);

    // 4. 낙관적 동시성 충돌 (DbUpdateConcurrencyException) 시뮬레이션
    Task<string> SimulateConcurrencyConflictAsync(long productId, CancellationToken ct = default);

    // 5. 대시보드 통계 및 감사 로그
    Task<TutorialStatsDto> GetDashboardStatsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<AuditLogDto>> GetRecentAuditLogsAsync(int count = 15, CancellationToken ct = default);
}
