using System.Diagnostics;
using BlazorEfCoreTutorial.Domain.Entities;
using BlazorEfCoreTutorial.Domain.Enums;
using BlazorEfCoreTutorial.Infrastructure.Data;
using BlazorEfCoreTutorial.Services.DTOs;
using BlazorEfCoreTutorial.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlazorEfCoreTutorial.Services.Implementations;

/// <summary>
/// EF Core 10 특화 기능 검증 서비스
/// - ExecuteUpdateAsync (대량 일괄 업데이트)
/// - ExecuteDeleteAsync (대량 일괄 삭제)
/// - ToJson() 매핑 컬럼 쿼리
/// - ComplexProperty 기반 쿼리
/// - DbUpdateConcurrencyException 동시성 충돌 제어
/// </summary>
public class EfCoreFeatureService(
    IDbContextFactory<AppDbContext> contextFactory,
    ILogger<EfCoreFeatureService> logger) : IEfCoreFeatureService
{
    public async Task<BulkOperationResult> BulkUpdatePriceByCategoryAsync(string category, decimal discountPercent, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        var factor = 1m - (discountPercent / 100m);

        // EF Core 10 ExecuteUpdateAsync: 메모리 로딩 없이 SQL Server UPDATE 직접 실행
        var affected = await context.Products
            .Where(p => p.Category == category && p.Status == ProductStatus.Sale)
            .ExecuteUpdateAsync(setter => setter
                .SetProperty(p => p.Price, p => Math.Round(p.Price * factor, 0))
                .SetProperty(p => p.UpdatedAt, DateTime.UtcNow), ct);

        sw.Stop();

        var desc = $"카테고리 '{category}' 상품 {discountPercent}% 일괄 가격 조정";
        var sqlHint = $"UPDATE [Products] SET [Price] = ROUND([Price] * {factor:0.00}, 0), [UpdatedAt] = GETUTCDATE() WHERE [Category] = '{category}' AND [Status] = 1";

        // 실행 감사 로그 기록
        await context.AuditLogs.AddAsync(new AuditLog
        {
            OperationType = "ExecuteUpdateAsync",
            Description = desc,
            AffectedRows = affected,
            ElapsedMilliseconds = sw.ElapsedMilliseconds,
            Details = $"EF Core 10 ExecuteUpdateAsync 직접 실행. 메모리 엔티티 추적 없이 DB 수준에서 {affected}건 즉시 변경.",
            ExecutedAt = DateTime.UtcNow
        }, ct);
        await context.SaveChangesAsync(ct);

        logger.LogInformation("ExecuteUpdateAsync 완료: {Desc}, 변경 {Rows}건, 소요 {Time}ms", desc, affected, sw.ElapsedMilliseconds);

        return new BulkOperationResult
        {
            Success = true,
            AffectedRows = affected,
            ElapsedMilliseconds = sw.ElapsedMilliseconds,
            Message = $"'{category}' 카테고리 {affected}개 상품의 가격이 {discountPercent}% 할인 반영되었습니다.",
            GeneratedSqlHint = sqlHint
        };
    }

    public async Task<BulkOperationResult> BulkUpdateStatusAsync(ProductStatus fromStatus, ProductStatus toStatus, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        var affected = await context.Products
            .Where(p => p.Status == fromStatus)
            .ExecuteUpdateAsync(setter => setter
                .SetProperty(p => p.Status, toStatus)
                .SetProperty(p => p.UpdatedAt, DateTime.UtcNow), ct);

        sw.Stop();

        var desc = $"상품 상태 일괄 변경: {fromStatus} -> {toStatus}";
        var sqlHint = $"UPDATE [Products] SET [Status] = {(int)toStatus}, [UpdatedAt] = GETUTCDATE() WHERE [Status] = {(int)fromStatus}";

        await context.AuditLogs.AddAsync(new AuditLog
        {
            OperationType = "ExecuteUpdateAsync",
            Description = desc,
            AffectedRows = affected,
            ElapsedMilliseconds = sw.ElapsedMilliseconds,
            Details = $"EF Core 10 ExecuteUpdateAsync로 {fromStatus} 상태 상품 {affected}건을 {toStatus}로 변경.",
            ExecutedAt = DateTime.UtcNow
        }, ct);
        await context.SaveChangesAsync(ct);

        return new BulkOperationResult
        {
            Success = true,
            AffectedRows = affected,
            ElapsedMilliseconds = sw.ElapsedMilliseconds,
            Message = $"상태가 {fromStatus}인 상품 {affected}건이 {toStatus}로 변경되었습니다.",
            GeneratedSqlHint = sqlHint
        };
    }

    public async Task<BulkOperationResult> BulkDeleteSuspendedProductsAsync(CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        // 연관 주문이 없는 판매중지 상품만 안전하게 일괄 삭제
        var affected = await context.Products
            .Where(p => p.Status == ProductStatus.Suspended && !context.OrderItems.Any(oi => oi.ProductId == p.Id))
            .ExecuteDeleteAsync(ct);

        sw.Stop();

        var desc = "주문 이력 없는 판매중지 상품 일괄 삭제 (ExecuteDeleteAsync)";
        var sqlHint = "DELETE FROM [Products] WHERE [Status] = 3 AND NOT EXISTS (SELECT 1 FROM [OrderItems] WHERE [OrderItems].[ProductId] = [Products].[Id])";

        await context.AuditLogs.AddAsync(new AuditLog
        {
            OperationType = "ExecuteDeleteAsync",
            Description = desc,
            AffectedRows = affected,
            ElapsedMilliseconds = sw.ElapsedMilliseconds,
            Details = $"EF Core 10 ExecuteDeleteAsync 실행. 미사용 단종 상품 {affected}건 즉각 삭제 처리.",
            ExecutedAt = DateTime.UtcNow
        }, ct);
        await context.SaveChangesAsync(ct);

        return new BulkOperationResult
        {
            Success = true,
            AffectedRows = affected,
            ElapsedMilliseconds = sw.ElapsedMilliseconds,
            Message = $"판매중지 상품 중 주문 이력이 없는 {affected}건이 일괄 삭제되었습니다.",
            GeneratedSqlHint = sqlHint
        };
    }

    public async Task<BulkOperationResult> BulkDeleteAuditLogsAsync(int olderThanDays, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        var cutoff = DateTime.UtcNow.AddDays(-olderThanDays);

        var affected = await context.AuditLogs
            .Where(a => a.ExecutedAt < cutoff)
            .ExecuteDeleteAsync(ct);

        sw.Stop();

        return new BulkOperationResult
        {
            Success = true,
            AffectedRows = affected,
            ElapsedMilliseconds = sw.ElapsedMilliseconds,
            Message = $"{olderThanDays}일 이전의 과거 감사 로그 {affected}건이 정리되었습니다.",
            GeneratedSqlHint = $"DELETE FROM [AuditLogs] WHERE [ExecutedAt] < '{cutoff:yyyy-MM-dd HH:mm:ss}'"
        };
    }

    public async Task<IReadOnlyList<ProductDto>> SearchProductsByJsonTagAsync(string tag, CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        // EF Core 10 ToJson() 매핑 컬럼 내의 JSON 배열 탐색
        var query = context.Products
            .AsNoTracking()
            .Where(p => p.Attributes.Tags.Contains(tag));

        var items = await query.Select(p => new ProductDto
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
            CreatedAt = p.CreatedAt
        }).ToListAsync(ct);

        return items;
    }

    public async Task<IReadOnlyList<ProductDto>> SearchProductsByJsonWarrantyAsync(int minWarrantyMonths, CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        // EF Core 10 ToJson() JSON 프로퍼티 직접 조건절 쿼리
        var query = context.Products
            .AsNoTracking()
            .Where(p => p.Attributes.WarrantyMonths >= minWarrantyMonths);

        var items = await query.Select(p => new ProductDto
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
            CreatedAt = p.CreatedAt
        }).ToListAsync(ct);

        return items;
    }

    public async Task<string> SimulateConcurrencyConflictAsync(long productId, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();

        // 1. 사용자 A와 사용자 B가 각각 독립된 DbContext를 통해 동일한 상품을 동시 조회
        await using var contextUserA = await contextFactory.CreateDbContextAsync(ct);
        await using var contextUserB = await contextFactory.CreateDbContextAsync(ct);

        var productA = await contextUserA.Products.FirstOrDefaultAsync(p => p.Id == productId, ct);
        var productB = await contextUserB.Products.FirstOrDefaultAsync(p => p.Id == productId, ct);

        if (productA == null || productB == null)
        {
            return "테스트할 상품을 찾을 수 없습니다.";
        }

        var originalPrice = productA.Price;

        // 2. 사용자 B가 먼저 가격을 50,000원 인상하고 정상 커밋 (RowVersion이 DB에서 증가됨)
        productB.Price += 50000m;
        productB.UpdatedAt = DateTime.UtcNow;
        await contextUserB.SaveChangesAsync(ct);

        // 3. 사용자 A는 사용자 B의 변경 사실을 모른 채, 이전 RowVersion을 가진 상태에서 수량을 변경하여 저장을 시도함
        productA.StockQuantity += 10;
        productA.UpdatedAt = DateTime.UtcNow;

        string resultMessage;
        try
        {
            await contextUserA.SaveChangesAsync(ct);
            resultMessage = "충돌이 감지되지 않았습니다. (동시성 토큰 설정 점검 필요)";
        }
        catch (DbUpdateConcurrencyException ex)
        {
            sw.Stop();
            var entry = ex.Entries.Single();
            var databaseValues = await entry.GetDatabaseValuesAsync(ct);

            var dbPrice = databaseValues != null ? databaseValues[nameof(Product.Price)] : "N/A";
            var currentAttemptedStock = entry.CurrentValues[nameof(Product.StockQuantity)];

            resultMessage = $"""
                [동시성 충돌 감지 성공 - DbUpdateConcurrencyException 발생]
                - 대상 상품 ID: {productId} ({productA.Name})
                - 초기 가격: {originalPrice:N0}원
                - 사용자 B 선행 커밋: 가격을 {dbPrice:N0}원으로 수정 완료 (RowVersion 갱신됨)
                - 사용자 A 후행 저장 시도: 재고 {currentAttemptedStock}개 수정 시도하였으나 충돌 차단됨
                - 원인: SQL Server ROWVERSION 바이너리 토큰 불일치 (낙관적 락 발동)
                - 처리 소요 시간: {sw.ElapsedMilliseconds}ms
                """;

            // 감사 로그 기록
            await using var auditContext = await contextFactory.CreateDbContextAsync(ct);
            await auditContext.AuditLogs.AddAsync(new AuditLog
            {
                OperationType = "ConcurrencyConflict",
                Description = $"상품 ID {productId} 동시성 충돌 감지 및 방어 성공",
                AffectedRows = 0,
                ElapsedMilliseconds = sw.ElapsedMilliseconds,
                Details = resultMessage,
                ExecutedAt = DateTime.UtcNow
            }, ct);
            await auditContext.SaveChangesAsync(ct);

            logger.LogWarning("동시성 충돌 정상 포착 및 기록: ProductId={ProductId}", productId);
        }

        return resultMessage;
    }

    public async Task<TutorialStatsDto> GetDashboardStatsAsync(CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        var totalProducts = await context.Products.CountAsync(ct);
        var saleProducts = await context.Products.CountAsync(p => p.Status == ProductStatus.Sale, ct);
        var soldOutProducts = await context.Products.CountAsync(p => p.Status == ProductStatus.SoldOut, ct);
        var suspendedProducts = await context.Products.CountAsync(p => p.Status == ProductStatus.Suspended, ct);

        var totalOrders = await context.Orders.CountAsync(ct);
        var totalSales = await context.Orders.Where(o => o.Status != OrderStatus.Cancelled).SumAsync(o => o.TotalAmount, ct);
        var totalLogs = await context.AuditLogs.CountAsync(ct);

        return new TutorialStatsDto
        {
            TotalProducts = totalProducts,
            SaleProducts = saleProducts,
            SoldOutProducts = soldOutProducts,
            SuspendedProducts = suspendedProducts,
            TotalOrders = totalOrders,
            TotalSalesAmount = totalSales,
            TotalAuditLogs = totalLogs,
            JsonIndexedItems = totalProducts
        };
    }

    public async Task<IReadOnlyList<AuditLogDto>> GetRecentAuditLogsAsync(int count = 15, CancellationToken ct = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(ct);

        return await context.AuditLogs
            .AsNoTracking()
            .OrderByDescending(a => a.ExecutedAt)
            .Take(count)
            .Select(a => new AuditLogDto
            {
                Id = a.Id,
                OperationType = a.OperationType,
                Description = a.Description,
                AffectedRows = a.AffectedRows,
                ElapsedMilliseconds = a.ElapsedMilliseconds,
                Details = a.Details,
                ExecutedAt = a.ExecutedAt
            })
            .ToListAsync(ct);
    }
}
