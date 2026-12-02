using System.Text.Json;
using BzEfCore.Web.Domain.Constants;
using BzEfCore.Web.Domain.Entities;
using BzEfCore.Web.Domain.ValueObjects;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BzEfCore.Web.Infrastructure.Data.Seed;

/// <summary>
/// 엔터프라이즈 데모용 대량 기초 데이터 시더.
/// 공통코드, 부서, 사원(200명+), 고객사(100개사+), 상품분류(12개), 상품(150개+), 주문(500건+) 및 주문상세를 생성한다.
/// </summary>
public sealed class DataSeeder(
    IDbContextFactory<AppDbContext> dbFactory,
    ILogger<DataSeeder> logger)
{
    private readonly Random _random = new(20261019);

    public async Task SeedAllAsync(bool forceRecreate = false)
    {
        await using var db = await dbFactory.CreateDbContextAsync();

        if (forceRecreate)
        {
            logger.LogWarning("기존 데이터베이스를 삭제하고 다시 생성합니다...");
            await db.Database.EnsureDeletedAsync();
        }

        var created = await db.Database.EnsureCreatedAsync();
        if (created)
        {
            logger.LogInformation("데이터베이스 및 테이블 스키마가 성공적으로 생성되었습니다.");
        }

        // 이미 공통코드가 존재하면 시딩 건너뜀 (forceRecreate 아닐 때)
        if (!forceRecreate && await db.CommCodeGroups.AnyAsync())
        {
            logger.LogInformation("이미 기초 데이터가 존재하므로 시딩을 건너뜁니다.");
            return;
        }

        logger.LogInformation("=== 대량 기초 데이터 시딩을 시작합니다 ===");

        // 1. 공통코드 그룹 및 코드 등록
        await SeedCommCodesAsync(db);

        // 2. 부서 계층 구조 등록
        var deptDict = await SeedDepartmentsAsync(db);

        // 3. 사원 등록 (200명+)
        var employees = await SeedEmployeesAsync(db, deptDict);

        // 4. 부서장 매핑 업데이트 (부서별 상위 직급 사원을 부서장으로 지정)
        await UpdateDepartmentManagersAsync(db, deptDict, employees);

        // 5. 상품 카테고리 및 상품 등록 (150개+)
        var products = await SeedProductsAsync(db);

        // 6. 고객사 등록 (100개사+)
        var customers = await SeedCustomersAsync(db);

        // 7. 주문 및 주문 상세 등록 (500건+, 1500건+ 상세)
        await SeedOrdersAsync(db, customers, employees, products);

        logger.LogInformation("=== 모든 대량 기초 데이터 시딩 완료! ===");
    }

    private async Task SeedCommCodesAsync(AppDbContext db)
    {
        logger.LogInformation("공통코드 시딩 중...");
        var groups = new List<CommCodeGroup>();
        var codes = new List<CommCode>();

        foreach (var g in SeedData.CodeGroups)
        {
            groups.Add(new CommCodeGroup
            {
                GroupCode = g.GroupCode,
                GroupName = g.GroupName,
                Description = g.Description,
                IsUse = true
            });

            int order = 1;
            foreach (var c in g.Codes)
            {
                codes.Add(new CommCode
                {
                    GroupCode = g.GroupCode,
                    Code = c.Code,
                    CodeName = c.Name,
                    Attr1 = c.Attr1,
                    Attr2 = c.Attr2,
                    SortOrder = order++,
                    IsUse = true
                });
            }
        }

        await db.CommCodeGroups.AddRangeAsync(groups);
        await db.CommCodes.AddRangeAsync(codes);
        await db.SaveChangesAsync();
        logger.LogInformation("공통코드 완료: 그룹 {GroupCount}개, 코드 {CodeCount}개", groups.Count, codes.Count);
    }

    private async Task<Dictionary<string, int>> SeedDepartmentsAsync(AppDbContext db)
    {
        logger.LogInformation("부서 계층 시딩 중...");
        var deptDict = new Dictionary<string, int>();

        // 1단계: 루트 부서들 먼저 저장
        var rootDefs = SeedData.Departments.Where(d => d.ParentCode == null).ToList();
        var rootEntities = rootDefs.Select((d, idx) => new Department
        {
            DeptCode = d.Code,
            DeptName = d.Name,
            ParentId = null,
            SortOrder = (idx + 1) * 10,
            IsUse = true
        }).ToList();

        await db.Departments.AddRangeAsync(rootEntities);
        await db.SaveChangesAsync();

        foreach (var r in rootEntities)
        {
            deptDict[r.DeptCode] = r.Id;
        }

        // 2단계: 1차 하위 부서들(본부)
        var level1Defs = SeedData.Departments.Where(d => d.ParentCode != null && deptDict.ContainsKey(d.ParentCode)).ToList();
        var level1Entities = level1Defs.Select((d, idx) => new Department
        {
            DeptCode = d.Code,
            DeptName = d.Name,
            ParentId = deptDict[d.ParentCode!],
            SortOrder = (idx + 1) * 10,
            IsUse = true
        }).ToList();

        await db.Departments.AddRangeAsync(level1Entities);
        await db.SaveChangesAsync();

        foreach (var l1 in level1Entities)
        {
            deptDict[l1.DeptCode] = l1.Id;
        }

        // 3단계: 2차 하위 부서들(팀)
        var level2Defs = SeedData.Departments.Where(d => d.ParentCode != null && deptDict.ContainsKey(d.ParentCode) && !deptDict.ContainsKey(d.Code)).ToList();
        var level2Entities = level2Defs.Select((d, idx) => new Department
        {
            DeptCode = d.Code,
            DeptName = d.Name,
            ParentId = deptDict[d.ParentCode!],
            SortOrder = (idx + 1) * 10,
            IsUse = true
        }).ToList();

        await db.Departments.AddRangeAsync(level2Entities);
        await db.SaveChangesAsync();

        foreach (var l2 in level2Entities)
        {
            deptDict[l2.DeptCode] = l2.Id;
        }

        logger.LogInformation("부서 계층 완료: 총 {Count}개 부서 등록", deptDict.Count);
        return deptDict;
    }

    private async Task<List<Employee>> SeedEmployeesAsync(AppDbContext db, Dictionary<string, int> deptDict)
    {
        logger.LogInformation("사원 대량 시딩 중 (200명 목표)...");
        var positions = new[] { "POS01", "POS02", "POS03", "POS04", "POS05", "POS06", "POS07", "POS08", "POS09", "POS10" };
        var positionSalaries = new Dictionary<string, (int min, int max)>
        {
            ["POS01"] = (34_000_000, 40_000_000),
            ["POS02"] = (39_000_000, 46_000_000),
            ["POS03"] = (45_000_000, 55_000_000),
            ["POS04"] = (54_000_000, 68_000_000),
            ["POS05"] = (67_000_000, 82_000_000),
            ["POS06"] = (80_000_000, 105_000_000),
            ["POS07"] = (100_000_000, 130_000_000),
            ["POS08"] = (125_000_000, 160_000_000),
            ["POS09"] = (150_000_000, 200_000_000),
            ["POS10"] = (250_000_000, 350_000_000),
        };

        var deptIds = deptDict.Values.ToList();
        var employees = new List<Employee>();
        int empNoSeq = 20200001;

        // 대표이사 먼저 1명 생성
        var ceo = new Employee
        {
            EmpNo = (empNoSeq++).ToString(),
            EmpName = "김대표",
            EmpNameEn = "Dae-pyo Kim",
            DeptId = deptDict["D000"],
            PositionCode = "POS10",
            StatusCode = EmpStatuses.Active,
            Email = "ceo@bzefcore.com",
            Phone = "010-1000-0001",
            HireDate = new DateOnly(2018, 1, 1),
            BirthDate = new DateOnly(1972, 5, 14),
            Salary = 300_000_000m,
            Address = new Address { ZipCode = "06000", Address1 = "서울특별시 강남구 테헤란로 100", Address2 = "101동 1501호" }
        };
        employees.Add(ceo);

        // 부서별 균형 있는 사원 분포 생성
        int targetTotal = 210;
        int remaining = targetTotal - 1;

        while (remaining > 0)
        {
            foreach (var (deptCode, deptId) in deptDict)
            {
                if (deptCode == "D000") continue; // 본사는 대표이사 1명
                if (remaining <= 0) break;

                // 직급 가중치 (사원/대리/과장 비중 높음)
                string pos = GetWeightedPosition();
                var (minSal, maxSal) = positionSalaries[pos];
                decimal salary = _random.Next(minSal / 10000, maxSal / 10000) * 10000m;

                string surname = SeedData.Surnames[_random.Next(SeedData.Surnames.Length)];
                string given = SeedData.GivenFirst[_random.Next(SeedData.GivenFirst.Length)] +
                               SeedData.GivenSecond[_random.Next(SeedData.GivenSecond.Length)];
                string name = surname + given;

                // 재직 상태 가중치
                int statusRoll = _random.Next(100);
                string status = statusRoll switch
                {
                    < 88 => EmpStatuses.Active,
                    < 94 => EmpStatuses.Probation,
                    < 98 => EmpStatuses.Leave,
                    _ => EmpStatuses.Retired
                };

                int hireYear = _random.Next(2019, 2026);
                int hireMonth = _random.Next(1, 13);
                int hireDay = _random.Next(1, 28);
                var hireDate = new DateOnly(hireYear, hireMonth, hireDay);

                int birthYear = _random.Next(1975, 2002);
                int birthMonth = _random.Next(1, 13);
                int birthDay = _random.Next(1, 28);
                var birthDate = new DateOnly(birthYear, birthMonth, birthDay);

                var region = PickRandomRegion();
                string road = SeedData.Roads[_random.Next(SeedData.Roads.Length)];
                int buildingNo = _random.Next(1, 350);
                int zip = _random.Next(10000, 99999);

                var emp = new Employee
                {
                    EmpNo = (empNoSeq++).ToString(),
                    EmpName = name,
                    EmpNameEn = $"{given} {surname}",
                    DeptId = deptId,
                    PositionCode = pos,
                    StatusCode = status,
                    Email = $"emp{empNoSeq % 10000:D4}@bzefcore.com",
                    Phone = $"010-{_random.Next(2000, 9999)}-{_random.Next(1000, 9999)}",
                    HireDate = hireDate,
                    BirthDate = birthDate,
                    Salary = salary,
                    Address = new Address
                    {
                        ZipCode = zip.ToString(),
                        Address1 = $"{region.Name} {region.Districts[_random.Next(region.Districts.Length)]} {road} {buildingNo}",
                        Address2 = $"{_random.Next(101, 150)}동 {_random.Next(101, 2504)}호"
                    }
                };

                employees.Add(emp);
                remaining--;
            }
        }

        await db.Employees.AddRangeAsync(employees);
        await db.SaveChangesAsync();
        logger.LogInformation("사원 시딩 완료: 총 {Count}명 등록", employees.Count);
        return employees;
    }

    private static async Task UpdateDepartmentManagersAsync(AppDbContext db, Dictionary<string, int> deptDict, List<Employee> employees)
    {
        // 각 부서의 가장 높은 직급 사원을 부서장(ManagerEmpId)으로 지정
        foreach (var (deptCode, deptId) in deptDict)
        {
            var deptEmps = employees.Where(e => e.DeptId == deptId && e.StatusCode == EmpStatuses.Active).ToList();
            if (deptEmps.Count == 0) continue;

            // 직급 높은 순 정렬
            var manager = deptEmps.OrderByDescending(e => e.PositionCode).First();
            await db.Departments
                .Where(d => d.Id == deptId)
                .ExecuteUpdateAsync(s => s.SetProperty(d => d.ManagerEmpId, manager.Id));
        }
    }

    private async Task<List<Product>> SeedProductsAsync(AppDbContext db)
    {
        logger.LogInformation("상품 카테고리 및 상품 시딩 중...");
        var categories = new List<ProductCategory>();
        int sort = 10;
        foreach (var c in SeedData.Categories)
        {
            categories.Add(new ProductCategory
            {
                CategoryCode = c.Code,
                CategoryName = c.Name,
                SortOrder = sort,
                IsUse = true
            });
            sort += 10;
        }

        await db.ProductCategories.AddRangeAsync(categories);
        await db.SaveChangesAsync();

        var products = new List<Product>();
        int prodNo = 1001;

        foreach (var cat in categories)
        {
            var def = SeedData.Categories.First(c => c.Code == cat.CategoryCode);
            foreach (var itemName in def.Items)
            {
                foreach (var variant in SeedData.ProductVariants)
                {
                    int priceRange = def.MaxPrice - def.MinPrice;
                    decimal unitPrice = (def.MinPrice + _random.Next(0, priceRange / 10000 + 1) * 10000);
                    if (variant == "프로") unitPrice = Math.Round(unitPrice * 1.25m / 1000m) * 1000m;
                    decimal costPrice = Math.Round(unitPrice * 0.65m / 1000m) * 1000m;

                    int stock = _random.Next(10, 300);
                    int safety = Math.Max(5, stock / 5);

                    // 스펙 JSON 및 태그 구성
                    string maker = SeedData.Manufacturers[_random.Next(SeedData.Manufacturers.Length)];
                    string origin = SeedData.Origins[_random.Next(SeedData.Origins.Length)];
                    string color = SeedData.Colors[_random.Next(SeedData.Colors.Length)];
                    int warrantyMonths = _random.Next(1, 4) * 12;
                    decimal weightKg = Math.Round((decimal)(_random.Next(300, 3500) / 1000.0), 2);

                    // 무작위 2~3개 태그
                    var selectedTags = SeedData.Tags.OrderBy(_ => _random.Next()).Take(_random.Next(1, 4)).ToList();

                    var prod = new Product
                    {
                        ProductCode = $"PRD-{cat.CategoryCode}-{prodNo++}",
                        ProductName = $"{itemName} {variant} ({maker})",
                        CategoryId = cat.Id,
                        UnitCode = def.Unit,
                        UnitPrice = unitPrice,
                        CostPrice = costPrice,
                        StockQty = stock,
                        SafetyStock = safety,
                        IsActive = true,
                        Spec = new ProductSpec
                        {
                            Model = $"MD-{_random.Next(100, 999)}-{maker[..2]}",
                            Manufacturer = maker,
                            Origin = origin,
                            WarrantyMonths = warrantyMonths,
                            Color = color,
                            WeightKg = weightKg
                        },
                        Tags = selectedTags
                    };
                    products.Add(prod);
                }
            }
        }

        await db.Products.AddRangeAsync(products);
        await db.SaveChangesAsync();
        logger.LogInformation("상품 시딩 완료: 카테고리 {CatCount}개, 상품 {ProdCount}개 등록", categories.Count, products.Count);
        return products;
    }

    private async Task<List<Customer>> SeedCustomersAsync(AppDbContext db)
    {
        logger.LogInformation("고객사 대량 시딩 중 (120개사 목표)...");
        var types = new[] { "CORP", "INDV", "PUBLIC", "OVERSEAS" };
        var grades = new[] { "VIP", "GOLD", "SILVER", "BRONZE", "NORMAL" };
        var gradeLimits = new Dictionary<string, (int min, int max)>
        {
            ["VIP"] = (300_000_000, 1_000_000_000),
            ["GOLD"] = (100_000_000, 300_000_000),
            ["SILVER"] = (50_000_000, 100_000_000),
            ["BRONZE"] = (20_000_000, 50_000_000),
            ["NORMAL"] = (5_000_000, 20_000_000),
        };

        var customers = new List<Customer>();
        int custNo = 10001;

        // 1. 공공기관 고객사
        foreach (var pubName in SeedData.PublicInstitutions)
        {
            var reg = SeedData.Regions.First(r => r.Code == "SEOUL" || r.Code == "SEJONG");
            customers.Add(new Customer
            {
                CustomerCode = $"CUST-{custNo++}",
                CustomerName = pubName,
                BizRegNo = GenerateBizRegNo(),
                CeoName = $"{SeedData.Surnames[_random.Next(SeedData.Surnames.Length)]}기관장",
                TypeCode = "PUBLIC",
                GradeCode = "VIP",
                RegionCode = reg.Code,
                Phone = $"{reg.AreaCode}-{_random.Next(2000, 8999)}-{_random.Next(1000, 9999)}",
                Email = $"contact@{pubName.GetHashCode():x}.go.kr",
                CreditLimit = 1_000_000_000m,
                Memo = "공공조달 나라장터 우수 수요기관",
                Address = new Address
                {
                    ZipCode = _random.Next(10000, 99999).ToString(),
                    Address1 = $"{reg.Name} {reg.Districts[0]} 정부청사로 100",
                    Address2 = "본관 3층"
                },
                Contacts =
                [
                    new CustomerContact
                    {
                        Name = $"{SeedData.Surnames[_random.Next(SeedData.Surnames.Length)]}주무관",
                        Position = "구매총괄",
                        Phone = $"010-{_random.Next(2000, 9999)}-{_random.Next(1000, 9999)}",
                        Email = "procure@institution.go.kr",
                        IsPrimary = true
                    }
                ]
            });
        }

        // 2. 해외 고객사
        foreach (var osName in SeedData.OverseasCompanies)
        {
            customers.Add(new Customer
            {
                CustomerCode = $"CUST-{custNo++}",
                CustomerName = osName,
                BizRegNo = null,
                CeoName = "Global Director",
                TypeCode = "OVERSEAS",
                GradeCode = "GOLD",
                RegionCode = "SEOUL",
                Phone = $"+1-800-{_random.Next(100, 999)}-{_random.Next(1000, 9999)}",
                Email = $"orders@{osName.ToLower().Replace(" ", "").Replace(".", "")}.com",
                CreditLimit = 500_000_000m,
                Memo = "Overseas Partner, English Communication Preferred",
                Address = new Address { ZipCode = "99999", Address1 = "International Business Center", Address2 = "Suite 500" },
                Contacts =
                [
                    new CustomerContact { Name = "John Smith", Position = "VP of Procurement", Phone = "+1-555-0199", Email = "jsmith@overseas.com", IsPrimary = true }
                ]
            });
        }

        // 3. 일반 기업 및 개인 고객사 채우기 (총 120개사 이상)
        int targetCusts = 125;
        while (customers.Count < targetCusts)
        {
            var reg = PickRandomRegion();
            string pfx = SeedData.CompanyPrefixes[_random.Next(SeedData.CompanyPrefixes.Length)];
            string sfx = SeedData.CompanySuffixes[_random.Next(SeedData.CompanySuffixes.Length)];
            string cname = $"(주){pfx}{sfx}";

            string type = _random.Next(10) < 8 ? "CORP" : "INDV";
            string grade = grades[_random.Next(grades.Length)];
            var (minLmt, maxLmt) = gradeLimits[grade];
            decimal limit = _random.Next(minLmt / 1_000_000, maxLmt / 1_000_000) * 1_000_000m;

            string ceoName = SeedData.Surnames[_random.Next(SeedData.Surnames.Length)] +
                             SeedData.GivenFirst[_random.Next(SeedData.GivenFirst.Length)] +
                             SeedData.GivenSecond[_random.Next(SeedData.GivenSecond.Length)];

            string road = SeedData.Roads[_random.Next(SeedData.Roads.Length)];
            string dist = reg.Districts[_random.Next(reg.Districts.Length)];

            // 1~3명 담당자 JSON 리스트 생성
            var contacts = new List<CustomerContact>();
            int contactCount = _random.Next(1, 4);
            for (int i = 0; i < contactCount; i++)
            {
                string cPerson = SeedData.Surnames[_random.Next(SeedData.Surnames.Length)] +
                                 SeedData.GivenFirst[_random.Next(SeedData.GivenFirst.Length)] +
                                 SeedData.GivenSecond[_random.Next(SeedData.GivenSecond.Length)];
                contacts.Add(new CustomerContact
                {
                    Name = cPerson,
                    Position = SeedData.ContactPositions[_random.Next(SeedData.ContactPositions.Length)],
                    Phone = $"010-{_random.Next(2000, 9999)}-{_random.Next(1000, 9999)}",
                    Email = $"contact{i + 1}@{pfx.GetHashCode():x}.co.kr",
                    IsPrimary = (i == 0)
                });
            }

            customers.Add(new Customer
            {
                CustomerCode = $"CUST-{custNo++}",
                CustomerName = cname,
                BizRegNo = GenerateBizRegNo(),
                CeoName = ceoName,
                TypeCode = type,
                GradeCode = grade,
                RegionCode = reg.Code,
                Phone = $"{reg.AreaCode}-{_random.Next(2000, 8999)}-{_random.Next(1000, 9999)}",
                Email = $"info@{pfx.GetHashCode():x}.co.kr",
                CreditLimit = limit,
                Memo = $"{grade} 등급 고객사 - 정기 결제 및 여신 관리 대상",
                Address = new Address
                {
                    ZipCode = _random.Next(10000, 99999).ToString(),
                    Address1 = $"{reg.Name} {dist} {road} {_random.Next(1, 400)}",
                    Address2 = $"{_random.Next(1, 15)}층"
                },
                Contacts = contacts
            });
        }

        await db.Customers.AddRangeAsync(customers);
        await db.SaveChangesAsync();
        logger.LogInformation("고객사 시딩 완료: 총 {Count}개사 등록", customers.Count);
        return customers;
    }

    private async Task SeedOrdersAsync(
        AppDbContext db,
        List<Customer> customers,
        List<Employee> employees,
        List<Product> products)
    {
        logger.LogInformation("주문 및 주문 상세 대량 시딩 중 (600건 목표)...");

        // 영업부서 사원들 우선 선정
        var salesEmps = employees.Where(e => e.StatusCode == EmpStatuses.Active).ToList();
        var orderStatuses = new[] { OrderStatuses.Received, OrderStatuses.Confirmed, OrderStatuses.Shipping, OrderStatuses.Delivered, OrderStatuses.Canceled };
        var payMethods = new[] { "CARD", "TRANSFER", "BILL", "CASH", "CREDIT" };

        var startDate = DateTime.Today.AddDays(-365);
        int totalDays = 365;
        int orderCount = 650;

        var orders = new List<Order>();
        int orderNoSeq = 100001;

        for (int i = 0; i < orderCount; i++)
        {
            var cust = customers[_random.Next(customers.Count)];
            var emp = salesEmps[_random.Next(salesEmps.Count)];
            var orderDate = startDate.AddDays(_random.Next(totalDays)).AddHours(_random.Next(9, 19)).AddMinutes(_random.Next(0, 60));

            // 주문 일자에 따라 상태 가중치 (오래된 주문일수록 Delivered 확률 높음)
            int daysAgo = (DateTime.Today - orderDate.Date).Days;
            string status;
            if (daysAgo > 60)
            {
                status = _random.Next(10) < 9 ? OrderStatuses.Delivered : OrderStatuses.Canceled;
            }
            else if (daysAgo > 14)
            {
                status = _random.Next(10) switch
                {
                    < 7 => OrderStatuses.Delivered,
                    < 9 => OrderStatuses.Shipping,
                    _ => OrderStatuses.Canceled
                };
            }
            else
            {
                status = _random.Next(10) switch
                {
                    < 3 => OrderStatuses.Received,
                    < 6 => OrderStatuses.Confirmed,
                    < 8 => OrderStatuses.Shipping,
                    < 9 => OrderStatuses.Delivered,
                    _ => OrderStatuses.Canceled
                };
            }

            string payMethod = payMethods[_random.Next(payMethods.Length)];
            DateOnly? deliveryDate = (status == OrderStatuses.Delivered || status == OrderStatuses.Shipping)
                ? DateOnly.FromDateTime(orderDate.AddDays(_random.Next(2, 5)))
                : null;

            var order = new Order
            {
                OrderNo = $"ORD-{orderDate:yyyyMMdd}-{orderNoSeq++}",
                OrderDate = orderDate,
                CustomerId = cust.Id,
                EmpId = emp.Id,
                StatusCode = status,
                PayMethodCode = payMethod,
                DeliveryDate = deliveryDate,
                Memo = status == OrderStatuses.Canceled ? "고객사 요청으로 인한 취소" : "정상 발주 출하 요청",
                ShipAddress = new Address
                {
                    ZipCode = cust.Address.ZipCode,
                    Address1 = cust.Address.Address1,
                    Address2 = cust.Address.Address2
                },
                TotalAmount = 0 // 상세 품목 추가 후 합산
            };

            // 1~6개 주문 상세 생성
            int itemCount = _random.Next(1, 7);
            var selectedProds = products.OrderBy(_ => _random.Next()).Take(itemCount).ToList();
            int line = 1;
            decimal total = 0;

            foreach (var p in selectedProds)
            {
                int qty = _random.Next(1, 15);
                decimal unitPrice = p.UnitPrice;
                var item = new OrderItem
                {
                    LineNo = line++,
                    ProductId = p.Id,
                    Qty = qty,
                    UnitPrice = unitPrice
                };
                order.Items.Add(item);
                total += qty * unitPrice;
            }

            order.TotalAmount = total;
            orders.Add(order);
        }

        // 메모리 및 일괄 성능을 위해 100건씩 분할 저장
        for (int i = 0; i < orders.Count; i += 100)
        {
            var chunk = orders.Skip(i).Take(100).ToList();
            await db.Orders.AddRangeAsync(chunk);
            await db.SaveChangesAsync();
        }

        logger.LogInformation("주문 시딩 완료: 총 {OrderCount}건 주문 및 {ItemCount}개 상세 등록",
            orders.Count, orders.Sum(o => o.Items.Count));
    }

    private string GetWeightedPosition()
    {
        int roll = _random.Next(100);
        return roll switch
        {
            < 30 => "POS01", // 사원 30%
            < 55 => "POS02", // 주임 25%
            < 75 => "POS03", // 대리 20%
            < 87 => "POS04", // 과장 12%
            < 94 => "POS05", // 차장 7%
            < 98 => "POS06", // 부장 4%
            _ => "POS07"     // 이사 2%
        };
    }

    private SeedData.RegionDef PickRandomRegion()
    {
        int totalWeight = SeedData.RegionWeights.Sum();
        int roll = _random.Next(totalWeight);
        int acc = 0;
        for (int i = 0; i < SeedData.Regions.Length; i++)
        {
            acc += SeedData.RegionWeights[i];
            if (roll < acc) return SeedData.Regions[i];
        }
        return SeedData.Regions[0];
    }

    private string GenerateBizRegNo()
    {
        return $"{_random.Next(100, 999)}-{_random.Next(10, 99)}-{_random.Next(10000, 99999)}";
    }
}
