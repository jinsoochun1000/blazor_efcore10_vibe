using BlazorEfCoreTutorial.Domain.Entities;
using BlazorEfCoreTutorial.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace BlazorEfCoreTutorial.Infrastructure.Data;

/// <summary>
/// 데이터베이스 자동 생성 및 초기 시드 데이터 공급자
/// </summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(IDbContextFactory<AppDbContext> dbContextFactory, ILogger logger)
    {
        try
        {
            await using var context = await dbContextFactory.CreateDbContextAsync();

            logger.LogInformation("데이터베이스 테이블 스키마 확인 중 (IRelationalDatabaseCreator)...");
            var databaseCreator = context.GetService<Microsoft.EntityFrameworkCore.Storage.IRelationalDatabaseCreator>();
            if (!await databaseCreator.HasTablesAsync())
            {
                logger.LogInformation("테이블이 존재하지 않아 신규 테이블 스키마 생성을 진행합니다 (CreateTablesAsync)...");
                await databaseCreator.CreateTablesAsync();
                logger.LogInformation("EF Core 10 테이블 스키마가 성공적으로 생성되었습니다.");
            }
            else
            {
                logger.LogInformation("기존 테이블 스키마가 확인되었습니다.");
            }

            // 시드 데이터가 이미 있는지 확인
            if (await context.Products.AnyAsync())
            {
                logger.LogInformation("이미 시드 데이터가 존재합니다. 시딩을 건너뜁니다.");
                return;
            }

            logger.LogInformation("EF Core 10 튜토리얼용 초기 시드 데이터를 생성합니다...");

            // 1. 상품 시드 데이터 (ComplexProperty + JSON Column 적용)
            var products = new List<Product>
            {
                new()
                {
                    Code = "PRD-2026-001",
                    Name = "울트라와이드 커브드 모니터 38인치",
                    Category = "디스플레이",
                    Price = 1450000m,
                    StockQuantity = 25,
                    Status = ProductStatus.Sale,
                    SupplierContact = new SupplierContact("김상우 팀장", "swkim@displaysol.co.kr", "010-2345-6789"),
                    Attributes = new ProductAttributes
                    {
                        Manufacturer = "디스플레이솔루션즈",
                        ModelName = "UW-380X-PRO",
                        WarrantyMonths = 36,
                        Tags = ["38인치", "WQHD+", "144Hz", "USB-PD90W"],
                        Specs = new Dictionary<string, string>
                        {
                            ["해상도"] = "3840x1600",
                            ["패널"] = "Nano IPS",
                            ["주사율"] = "144Hz",
                            ["곡률"] = "2300R"
                        }
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-30)
                },
                new()
                {
                    Code = "PRD-2026-002",
                    Name = "인체공학 무소음 무선 기계식 키보드",
                    Category = "주변기기",
                    Price = 189000m,
                    StockQuantity = 80,
                    Status = ProductStatus.Sale,
                    SupplierContact = new SupplierContact("박민지 대리", "mjpark@keytech.kr", "010-3456-7890"),
                    Attributes = new ProductAttributes
                    {
                        Manufacturer = "키테크놀로지",
                        ModelName = "KT-ERGOSILENT-V2",
                        WarrantyMonths = 24,
                        Tags = ["무소음", "블루투스5.3", "핫스왑", "C타입"],
                        Specs = new Dictionary<string, string>
                        {
                            ["스위치"] = "저소음 적축 2세대",
                            ["연결방식"] = "Bluetooth + 2.4GHz + 유선",
                            ["배터리"] = "4000mAh"
                        }
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-28)
                },
                new()
                {
                    Code = "PRD-2026-003",
                    Name = "엔터프라이즈 AI 워크스테이션 랩탑 16인치",
                    Category = "PC/노트북",
                    Price = 3850000m,
                    StockQuantity = 12,
                    Status = ProductStatus.Sale,
                    SupplierContact = new SupplierContact("이동현 수석", "dhlee@nexussys.com", "010-4567-8901"),
                    Attributes = new ProductAttributes
                    {
                        Manufacturer = "넥서스시스템즈",
                        ModelName = "NX-AIWORK-16",
                        WarrantyMonths = 36,
                        Tags = ["AI가속기", "NPU", "OLED", "64GB RAM"],
                        Specs = new Dictionary<string, string>
                        {
                            ["CPU"] = "16코어 32스레드",
                            ["RAM"] = "DDR5 64GB",
                            ["GPU"] = "RTX 5080 Laptop 16GB",
                            ["SSD"] = "PCIe 5.0 2TB NVMe"
                        }
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-25)
                },
                new()
                {
                    Code = "PRD-2026-004",
                    Name = "프리미엄 메쉬 인체공학 사무용 체어",
                    Category = "사무용가구",
                    Price = 620000m,
                    StockQuantity = 45,
                    Status = ProductStatus.Sale,
                    SupplierContact = new SupplierContact("정유진 과장", "yjjeong@ergofurn.kr", "010-5678-9012"),
                    Attributes = new ProductAttributes
                    {
                        Manufacturer = "에르고퍼니처",
                        ModelName = "AIR-FLOW-900",
                        WarrantyMonths = 60,
                        Tags = ["올메쉬", "요추지지대", "알루미늄프레임"],
                        Specs = new Dictionary<string, string>
                        {
                            ["소재"] = "독일 수입 엘라스토머 메쉬",
                            ["최대하중"] = "150kg",
                            ["틸팅각도"] = "135도 4단계"
                        }
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-20)
                },
                new()
                {
                    Code = "PRD-2026-005",
                    Name = "스마트 전동 높낮이 조절 데스크 1800",
                    Category = "사무용가구",
                    Price = 780000m,
                    StockQuantity = 18,
                    Status = ProductStatus.Sale,
                    SupplierContact = new SupplierContact("정유진 과장", "yjjeong@ergofurn.kr", "010-5678-9012"),
                    Attributes = new ProductAttributes
                    {
                        Manufacturer = "에르고퍼니처",
                        ModelName = "SMART-LIFT-180",
                        WarrantyMonths = 60,
                        Tags = ["듀얼모터", "메모리4구", "충돌방지센서"],
                        Specs = new Dictionary<string, string>
                        {
                            ["상판크기"] = "1800 x 800 mm",
                            ["높이범위"] = "620 ~ 1270 mm",
                            ["모터"] = "덴마크 LINAK 듀얼 모터"
                        }
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-18)
                },
                new()
                {
                    Code = "PRD-2026-006",
                    Name = "썬더볼트 5 독 14-in-1 허브",
                    Category = "주변기기",
                    Price = 340000m,
                    StockQuantity = 50,
                    Status = ProductStatus.Sale,
                    SupplierContact = new SupplierContact("박민지 대리", "mjpark@keytech.kr", "010-3456-7890"),
                    Attributes = new ProductAttributes
                    {
                        Manufacturer = "키테크놀로지",
                        ModelName = "TB5-DOCK-PRO",
                        WarrantyMonths = 24,
                        Tags = ["Thunderbolt5", "8K60Hz", "140W PD", "10GbE"],
                        Specs = new Dictionary<string, string>
                        {
                            ["대역폭"] = "최대 120Gbps",
                            ["포트구성"] = "TB5 x 3, USB-A x 4, HDMI 2.1 x 2, 10GbE LAN",
                            ["충전"] = "호스트 140W 고속충전"
                        }
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-15)
                },
                new()
                {
                    Code = "PRD-2026-007",
                    Name = "액티브 노이즈 캔슬링 화상회의용 무선 헤드셋",
                    Category = "음향기기",
                    Price = 295000m,
                    StockQuantity = 35,
                    Status = ProductStatus.Sale,
                    SupplierContact = new SupplierContact("최진혁 이사", "jhchoi@acoustics.co.kr", "010-6789-0123"),
                    Attributes = new ProductAttributes
                    {
                        Manufacturer = "보이스어쿠스틱스",
                        ModelName = "VA-CONFCALL-70",
                        WarrantyMonths = 24,
                        Tags = ["하이브리드ANC", "AI빔포밍", "멀티포인트"],
                        Specs = new Dictionary<string, string>
                        {
                            ["마이크"] = "AI 딥러닝 주변소음 제거 4마이크",
                            ["배터리"] = "연속통화 40시간",
                            ["무게"] = "220g 초경량"
                        }
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-12)
                },
                new()
                {
                    Code = "PRD-2026-008",
                    Name = "4K 60FPS AI 오토트래킹 웹캠",
                    Category = "주변기기",
                    Price = 210000m,
                    StockQuantity = 0,
                    Status = ProductStatus.SoldOut,
                    SupplierContact = new SupplierContact("최진혁 이사", "jhchoi@acoustics.co.kr", "010-6789-0123"),
                    Attributes = new ProductAttributes
                    {
                        Manufacturer = "보이스어쿠스틱스",
                        ModelName = "CAM-TRACK-4K",
                        WarrantyMonths = 12,
                        Tags = ["4K UHD", "AI프레이밍", "HDR"],
                        Specs = new Dictionary<string, string>
                        {
                            ["센서"] = "1/2.8인치 소니 STARVIS CMOS",
                            ["시야각"] = "90도 초광각",
                            ["초점"] = "위상차 검출 오토포커스"
                        }
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-10)
                },
                new()
                {
                    Code = "PRD-2026-009",
                    Name = "엔터프라이즈 NAS 4베이 스토리지 서버",
                    Category = "네트워크/서버",
                    Price = 1150000m,
                    StockQuantity = 10,
                    Status = ProductStatus.Sale,
                    SupplierContact = new SupplierContact("이동현 수석", "dhlee@nexussys.com", "010-4567-8901"),
                    Attributes = new ProductAttributes
                    {
                        Manufacturer = "넥서스시스템즈",
                        ModelName = "NX-NAS-400X",
                        WarrantyMonths = 36,
                        Tags = ["4Bay", "2.5GbE", "M.2 NVMe캐시", "스냅샷"],
                        Specs = new Dictionary<string, string>
                        {
                            ["프로세서"] = "4코어 2.7GHz x86",
                            ["기본메모리"] = "8GB DDR4 (최대 32GB)",
                            ["네트워크"] = "2.5GbE 포트 2개 (Link Aggregation)"
                        }
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-8)
                },
                new()
                {
                    Code = "PRD-2026-010",
                    Name = "초고속 100W 3구 GaN 멀티 충전기",
                    Category = "소모품/충전기",
                    Price = 49000m,
                    StockQuantity = 150,
                    Status = ProductStatus.Sale,
                    SupplierContact = new SupplierContact("박민지 대리", "mjpark@keytech.kr", "010-3456-7890"),
                    Attributes = new ProductAttributes
                    {
                        Manufacturer = "키테크놀로지",
                        ModelName = "KT-GAN-100W",
                        WarrantyMonths = 12,
                        Tags = ["GaN질화갈륨", "100W초고속", "PD3.0", "초소형"],
                        Specs = new Dictionary<string, string>
                        {
                            ["출력포트"] = "USB-C x 2 + USB-A x 1",
                            ["크기"] = "65 x 65 x 30 mm",
                            ["보호회로"] = "과전류/과전압/과열방지 7단계"
                        }
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                },
                new()
                {
                    Code = "PRD-2026-011",
                    Name = "단종 테스트용 구형 마우스 패드",
                    Category = "소모품/충전기",
                    Price = 15000m,
                    StockQuantity = 0,
                    Status = ProductStatus.Suspended,
                    SupplierContact = new SupplierContact("테스트 담당자", "test@legacy.com", "010-0000-0000"),
                    Attributes = new ProductAttributes
                    {
                        Manufacturer = "레거시테크",
                        ModelName = "PAD-OLD-01",
                        WarrantyMonths = 0,
                        Tags = ["단종", "레거시"],
                        Specs = new Dictionary<string, string> { ["상태"] = "판매중단" }
                    },
                    CreatedAt = DateTime.UtcNow.AddDays(-60)
                }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();

            // 2. 주문 시드 데이터 (ComplexProperty ShippingAddress + 1:N Items)
            var p1 = products[0]; // 38인치 모니터 1450000
            var p2 = products[1]; // 기계식 키보드 189000
            var p4 = products[3]; // 사무용 체어 620000
            var p6 = products[5]; // 독 340000
            var p10 = products[9]; // 충전기 49000

            var orders = new List<Order>
            {
                new()
                {
                    OrderNumber = "ORD-20261015-0001",
                    CustomerName = "강민호",
                    CustomerPhone = "010-9111-2222",
                    ShippingAddress = new ShippingAddress("06234", "서울특별시 강남구 테헤란로 152", "강남파이낸스센터 18층", "경비실 위탁 요청"),
                    Status = OrderStatus.Delivered,
                    OrderDate = DateTime.UtcNow.AddDays(-4),
                    Notes = "VIP 고객 빠른 배송 요청",
                    Items =
                    [
                        new OrderItem
                        {
                            ProductId = p1.Id,
                            ProductName = p1.Name,
                            UnitPrice = p1.Price,
                            Quantity = 1,
                            SubTotal = p1.Price * 1
                        },
                        new OrderItem
                        {
                            ProductId = p2.Id,
                            ProductName = p2.Name,
                            UnitPrice = p2.Price,
                            Quantity = 2,
                            SubTotal = p2.Price * 2
                        }
                    ]
                },
                new()
                {
                    OrderNumber = "ORD-20261016-0002",
                    CustomerName = "윤서연",
                    CustomerPhone = "010-8222-3333",
                    ShippingAddress = new ShippingAddress("13494", "경기도 성남시 분당구 판교역로 166", "카카오판교아지트 A동 7층", "부재 시 문 앞 보관"),
                    Status = OrderStatus.Shipped,
                    OrderDate = DateTime.UtcNow.AddDays(-3),
                    Notes = "송장 번호 알림 발송 완료",
                    Items =
                    [
                        new OrderItem
                        {
                            ProductId = p4.Id,
                            ProductName = p4.Name,
                            UnitPrice = p4.Price,
                            Quantity = 2,
                            SubTotal = p4.Price * 2
                        }
                    ]
                },
                new()
                {
                    OrderNumber = "ORD-20261017-0003",
                    CustomerName = "한지원",
                    CustomerPhone = "010-7333-4444",
                    ShippingAddress = new ShippingAddress("04524", "서울특별시 중구 세종대로 110", "서울시청 정보기획과 3층"),
                    Status = OrderStatus.Paid,
                    OrderDate = DateTime.UtcNow.AddDays(-2),
                    Notes = "법인 전자세금계산서 발행 완료",
                    Items =
                    [
                        new OrderItem
                        {
                            ProductId = p6.Id,
                            ProductName = p6.Name,
                            UnitPrice = p6.Price,
                            Quantity = 3,
                            SubTotal = p6.Price * 3
                        },
                        new OrderItem
                        {
                            ProductId = p10.Id,
                            ProductName = p10.Name,
                            UnitPrice = p10.Price,
                            Quantity = 5,
                            SubTotal = p10.Price * 5
                        }
                    ]
                },
                new()
                {
                    OrderNumber = "ORD-20261018-0004",
                    CustomerName = "임태양",
                    CustomerPhone = "010-6444-5555",
                    ShippingAddress = new ShippingAddress("48058", "부산광역시 해운대구 센텀중앙로 78", "센텀그린타워 1204호", "배송 전 연락 요망"),
                    Status = OrderStatus.Pending,
                    OrderDate = DateTime.UtcNow.AddDays(-1),
                    Notes = "가상계좌 입금 대기 중",
                    Items =
                    [
                        new OrderItem
                        {
                            ProductId = p2.Id,
                            ProductName = p2.Name,
                            UnitPrice = p2.Price,
                            Quantity = 1,
                            SubTotal = p2.Price * 1
                        }
                    ]
                }
            };

            foreach (var order in orders)
            {
                order.TotalAmount = order.Items.Sum(i => i.SubTotal);
            }

            await context.Orders.AddRangeAsync(orders);

            // 3. 초기 감사 로그
            var initialLog = new AuditLog
            {
                OperationType = "DatabaseSeed",
                Description = "초기 샘플 상품 및 주문 데이터 시딩 완료",
                AffectedRows = products.Count + orders.Count,
                ElapsedMilliseconds = 120,
                Details = $"상품 {products.Count}건, 주문 {orders.Count}건 등록됨 (EF Core 10 ComplexProperty & JSON ToJson() 검증 준비)",
                ExecutedAt = DateTime.UtcNow
            };
            await context.AuditLogs.AddAsync(initialLog);

            await context.SaveChangesAsync();
            logger.LogInformation("초기 시드 데이터 및 감사 로그가 성공적으로 저장되었습니다.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "데이터베이스 초기화 및 시딩 중 오류가 발생했습니다.");
            throw;
        }
    }
}
