using CleanBlazorEfCore.Domain.Entities;
using CleanBlazorEfCore.Domain.Enums;
using CleanBlazorEfCore.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CleanBlazorEfCore.Infrastructure.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();
        var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();

        try
        {
            await using var context = await dbContextFactory.CreateDbContextAsync();
            logger.LogInformation("MS-SQL 데이터베이스 연결 및 스키마 검증을 시작합니다...");

            // 데이터베이스 생성 및 스키마 반영
            var created = await context.Database.EnsureCreatedAsync();
            if (created)
            {
                logger.LogInformation("데이터베이스 및 테이블 스키마가 성공적으로 생성되었습니다.");
            }
            else
            {
                logger.LogInformation("기존 데이터베이스와 테이블 스키마를 확인했습니다.");
            }

            // 시드 데이터 확인 및 삽입
            if (!await context.Categories.AnyAsync())
            {
                logger.LogInformation("초기 데모 카테고리 데이터를 생성합니다...");

                var categories = new List<Category>
                {
                    new() { Code = "CAT-ELEC", Name = "전자기기", Description = "컴퓨터, 스마트폰, 태블릿 및 가전기기", DisplayOrder = 1, IsActive = true },
                    new() { Code = "CAT-OFFC", Name = "사무용품", Description = "데스크 액세서리, 문구류 및 사무 소모품", DisplayOrder = 2, IsActive = true },
                    new() { Code = "CAT-FURN", Name = "인체공학가구", Description = "모션데스크, 인체공학 메쉬 체어 및 모니터암", DisplayOrder = 3, IsActive = true },
                    new() { Code = "CAT-ACC",  Name = "주변기기", Description = "기계식 키보드, 무선 마우스 및 도킹스테이션", DisplayOrder = 4, IsActive = true }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();

                logger.LogInformation("초기 데모 상품 데이터를 생성합니다...");

                var elec = categories[0];
                var offc = categories[1];
                var furn = categories[2];
                var acc  = categories[3];

                var products = new List<Product>
                {
                    new()
                    {
                        Sku = "PRD-M3MAX-01",
                        Name = "울트라북 Pro 16형 M3 Max (32GB / 1TB)",
                        Description = "차세대 워크스테이션급 고성능 랩톱",
                        Pricing = new ProductPricing(3890000m, 3200000m, 5.0m),
                        StockQuantity = 15,
                        Status = ProductStatus.Active,
                        CategoryId = elec.Id
                    },
                    new()
                    {
                        Sku = "PRD-4KDISP-02",
                        Name = "32인치 4K UHD IPS 전문가용 모니터",
                        Description = "DCI-P3 98% 색역 지원 정밀 캘리브레이션 모니터",
                        Pricing = new ProductPricing(850000m, 680000m, 0.0m),
                        StockQuantity = 28,
                        Status = ProductStatus.Active,
                        CategoryId = elec.Id
                    },
                    new()
                    {
                        Sku = "PRD-ERGO-03",
                        Name = "듀얼모터 전동 높이조절 모션데스크 (1600x800)",
                        Description = "메모리 프리셋 4개 지원 정숙형 듀얼 모터 데스크",
                        Pricing = new ProductPricing(540000m, 410000m, 8.0m),
                        StockQuantity = 12,
                        Status = ProductStatus.Active,
                        CategoryId = furn.Id
                    },
                    new()
                    {
                        Sku = "PRD-CHAIR-04",
                        Name = "프리미엄 하이엔드 풀메쉬 오피스 체어",
                        Description = "럼버 서포트 및 4D 암레스트 조절형 의자",
                        Pricing = new ProductPricing(720000m, 550000m, 10.0m),
                        StockQuantity = 8,
                        Status = ProductStatus.Active,
                        CategoryId = furn.Id
                    },
                    new()
                    {
                        Sku = "PRD-KEYB-05",
                        Name = "무선 가스켓 마운트 기계식 키보드 (황축)",
                        Description = "블루투스 5.2 / 2.4GHz 무선 핫스왑 지원 키보드",
                        Pricing = new ProductPricing(168000m, 120000m, 0.0m),
                        StockQuantity = 45,
                        Status = ProductStatus.Active,
                        CategoryId = acc.Id
                    },
                    new()
                    {
                        Sku = "PRD-MOUS-06",
                        Name = "초경량 마그네슘 합금 무선 마우스 (4K 수신기)",
                        Description = "무게 49g, PAW3395 센서 탑재 하이엔드 게이밍 마우스",
                        Pricing = new ProductPricing(135000m, 98000m, 5.0m),
                        StockQuantity = 60,
                        Status = ProductStatus.Active,
                        CategoryId = acc.Id
                    },
                    new()
                    {
                        Sku = "PRD-DOCK-07",
                        Name = "Thunderbolt 4 도킹스테이션 14-in-1",
                        Description = "최대 96W PD 충전 및 듀얼 4K 60Hz 동시 출력",
                        Pricing = new ProductPricing(290000m, 210000m, 12.0m),
                        StockQuantity = 0,
                        Status = ProductStatus.OutOfStock,
                        CategoryId = acc.Id
                    },
                    new()
                    {
                        Sku = "PRD-SHRED-08",
                        Name = "초미세 마이크로컷 보안 문서세단기",
                        Description = "연속 60분 가동, 2x10mm DIN P-5 등급 세단",
                        Pricing = new ProductPricing(220000m, 160000m, 0.0m),
                        StockQuantity = 5,
                        Status = ProductStatus.Active,
                        CategoryId = offc.Id
                    },
                    new()
                    {
                        Sku = "PRD-LAMP-09",
                        Name = "스마트 비대칭 스크린 모니터 조명바",
                        Description = "자동 조도 감지 센서, 무선 다이얼 리모컨 포함",
                        Pricing = new ProductPricing(89000m, 62000m, 0.0m),
                        StockQuantity = 34,
                        Status = ProductStatus.Active,
                        CategoryId = offc.Id
                    },
                    new()
                    {
                        Sku = "PRD-EARB-10",
                        Name = "액티브 노이즈 캔슬링 무선 헤드폰",
                        Description = "LDAC 고해상도 코덱 지원, 40시간 연속 재생",
                        Pricing = new ProductPricing(410000m, 310000m, 15.0m),
                        StockQuantity = 0,
                        Status = ProductStatus.OutOfStock,
                        CategoryId = elec.Id
                    },
                    new()
                    {
                        Sku = "PRD-LEGACY-11",
                        Name = "구형 USB 2.0 외장형 DVD-RW 레코더",
                        Description = "레거시 미디어 백업용 외장 드라이브 (단종 모델)",
                        Pricing = new ProductPricing(45000m, 30000m, 30.0m),
                        StockQuantity = 2,
                        Status = ProductStatus.Discontinued,
                        CategoryId = elec.Id
                    }
                };

                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();
                logger.LogInformation("데모 시드 데이터({CategoryCount}개 카테고리, {ProductCount}개 상품)가 성공적으로 입력되었습니다.", categories.Count, products.Count);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "데이터베이스 초기화 중 오류가 발생했습니다: {Message}", ex.Message);
            throw;
        }
    }
}
