# Blazor Web App + EF Core 10 바이브 코딩 튜토리얼

.NET 10 Blazor Web App(Interactive Server)과 **Entity Framework Core 10**, MudBlazor, MS-SQL Server로 만든 학습용 저장소입니다.
같은 규칙 문서(`rules.md`, `ui_ux.md`)와 작업 지시(`prompt.md`)를 AI 코딩 도구에 주어 만든 세 가지 구현을 비교할 수 있습니다.

| 폴더 | 솔루션 | 구조 | 주제 | 대상 DB |
|---|---|---|---|---|
| [clean_blazor_efcore/](clean_blazor_efcore/) | `CleanBlazorEfCore.slnx` | Clean Architecture (4개 프로젝트) | 상품·카테고리·고객(TB_CUST) CRUD, 대시보드 | `EFCORE1` |
| [gemini38f/](gemini38f/) | `BlazorEfCoreTutorial.slnx` | 단일 프로젝트, 폴더 계층 | 상품·주문·감사로그, EF Core 기능 실습(Lab) | `BZEFCORE2` |
| [opus55/](opus55/) | `BzEfCore.slnx` | 단일 프로젝트, 폴더 계층 | 공통코드·부서·사원·고객·상품·주문 (실무형 ERP 축소판) | `BZEFCORE1` |

세 프로젝트는 서로 독립적입니다. 각각 따로 빌드하고 실행하며, 사용하는 DB도 다릅니다.

---

## 1. 기술 스택

| 구분 | 내용 |
|---|---|
| 런타임 | .NET 10 (`net10.0`), C# 14 |
| UI | Blazor Web App (Interactive Server), MudBlazor 9.11 |
| 데이터 접근 | EF Core 10 (`Microsoft.EntityFrameworkCore.SqlServer` 10.0.x), Code-First |
| DB | MS-SQL Server 2022/2025 |
| 폰트 | Pretendard Variable (CDN) |
| IDE | Visual Studio 2026 또는 VS Code + C# Dev Kit |

> `opus55`의 csproj에는 Dapper, Identity 패키지가 참조되어 있지만 현재 코드에서는 사용하지 않습니다. `rules.md`의 "EF Core 전용" 원칙에 따라 데이터 접근은 EF Core로만 합니다.

---

## 2. 빠른 시작

### 2.1 사전 준비
- .NET SDK 10 이상 (`dotnet --version`)
- 접속 가능한 SQL Server와 프로젝트별 DB 계정. DB와 테이블은 앱이 처음 실행될 때 자동으로 만듭니다.

### 2.2 연결 문자열 설정 (필수)

보안을 위해 `appsettings.json`에는 연결 문자열이 **없습니다**. 개발 PC에서는 `dotnet user-secrets`로 등록합니다.
각 웹 프로젝트의 csproj에 `UserSecretsId`가 이미 들어 있으므로 아래 `set` 명령만 실행하면 됩니다.

```bash
# clean_blazor_efcore
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Server=<호스트>,1433;Database=EFCORE1;User Id=EFCORE1;Password=<비밀번호>;TrustServerCertificate=True;MultipleActiveResultSets=True;" \
  --project clean_blazor_efcore/src/CleanBlazorEfCore.Web

# gemini38f
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Server=<호스트>,1433;Database=BZEFCORE2;User Id=BZEFCORE2;Password=<비밀번호>;TrustServerCertificate=True;Encrypt=False;Connect Timeout=30;" \
  --project gemini38f

# opus55
dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
  "Server=<호스트>,1433;Database=BZEFCORE1;User Id=BZEFCORE1;Password=<비밀번호>;TrustServerCertificate=True;MultipleActiveResultSets=True;" \
  --project opus55/src/BzEfCore.Web
```

- 등록한 값 확인: `dotnet user-secrets list --project <경로>`
- user-secrets는 `ASPNETCORE_ENVIRONMENT=Development`일 때만 읽습니다. `launchSettings.json`이 이미 Development로 되어 있습니다.
- 운영 서버나 Docker에서는 환경변수 `ConnectionStrings__DefaultConnection`으로 넣습니다.
- 연결 문자열이 없으면 앱이 시작할 때 `InvalidOperationException`("연결 문자열이 설정되지 않았습니다")으로 멈춥니다.
- **비밀번호, 호스트 같은 접속 정보를 `appsettings*.json`, `prompt.md`, `doc/*.md`에 적어서 커밋하지 마세요.**

### 2.3 실행

```bash
dotnet run --project clean_blazor_efcore/src/CleanBlazorEfCore.Web   # http://localhost:5073 / https://localhost:7151
dotnet run --project gemini38f                                        # http://localhost:5003 / https://localhost:7078
dotnet run --project opus55/src/BzEfCore.Web                          # http://localhost:5217 / https://localhost:7281
```

HTTPS 프로필로 실행하려면 `--launch-profile https`를 붙입니다.

### 2.4 DB 자동 초기화

마이그레이션 파일은 없습니다. 앱이 시작할 때 스키마를 만들고 시드 데이터를 넣습니다.

| 프로젝트 | 방식 | 시드 생략 조건 |
|---|---|---|
| clean_blazor_efcore | `Database.EnsureCreatedAsync()` | `Categories`에 데이터가 있으면 |
| gemini38f | `IRelationalDatabaseCreator.HasTablesAsync()` → `CreateTablesAsync()` | `Products`에 데이터가 있으면 |
| opus55 | `EnsureCreatedAsync()`. `/admin/seed`에서 `EnsureDeletedAsync()` 후 다시 만들 수 있음 | `CommCodeGroups`에 데이터가 있으면 |

> ⚠️ `EnsureCreated` 방식은 **엔티티를 바꿔도 기존 테이블에 반영되지 않습니다.** 스키마를 바꿨다면 개발 DB의 테이블을 지우고(opus55는 `/admin/seed`의 재생성 기능 사용) 다시 실행하세요. 운영 환경에 쓰려면 EF Core Migrations(`dotnet ef migrations add`)로 바꿔야 합니다.

---

## 3. 저장소 구조와 작업 방식

```
.
├── README.md                ← 이 문서
├── .gitignore
├── clean_blazor_efcore/
│   ├── prompt.md            ← 현재 작업 지시
│   ├── rules.md             ← 아키텍처·코딩 규칙 (최우선)
│   ├── ui_ux.md             ← MudBlazor UI/UX 규칙
│   ├── doc/                 ← prompt_YYMMDD_HHMM.md(지시 기록), result_YYMMDD_HHMM.md(결과 보고)
│   └── src/ ...
├── gemini38f/  (같은 구성, 단일 프로젝트)
└── opus55/     (같은 구성, src/BzEfCore.Web)
```

### 3.1 바이브 코딩 작업 흐름

```mermaid
flowchart LR
    A[prompt.md 작성] --> B[AI 도구에 작업 지시]
    B --> C{규칙 확인}
    C -->|rules.md > ui_ux.md > prompt.md| D[코드 생성·수정]
    D --> E[빌드·실행 확인]
    E --> F[doc/prompt_YYMMDD_HHMM.md 복사]
    E --> G[doc/result_YYMMDD_HHMM.md 결과 기록]
```

- 규칙이 서로 충돌하면 **`rules.md` > `ui_ux.md` > `prompt.md`** 순으로 따릅니다. `prompt.md`가 규칙과 충돌하면 진행하기 전에 먼저 질문합니다.
- 결과 문서는 상대 경로만 쓰고, 민감정보는 `******`로 가리며, 구조와 흐름은 Mermaid 다이어그램으로 그립니다.
- `doc/result_*.md`에는 그때그때의 설계, 시퀀스, 검증 결과가 들어 있습니다. 기능을 고치기 전에 먼저 읽어 보세요.

---

## 4. 공통 아키텍처 규칙 (rules.md 요약)

```mermaid
flowchart TB
    UI["Components (Razor + MudBlazor)<br/>.razor / .razor.cs"] -->|DI 주입| SVC["Services<br/>비즈니스 로직"]
    SVC -->|IDbContextFactory| CTX["DbContext<br/>(메서드 단위 await using)"]
    CTX --> CFG["Configurations<br/>IEntityTypeConfiguration&lt;T&gt;"]
    CTX --> DB[(SQL Server)]
    SVC -.-> DTO["DTOs / PagedResult"]
    UI -.-> DTO
```

1. **계층 분리**: Razor의 `@code`에 데이터 접근 코드를 쓰지 않습니다. 반드시 Service 인터페이스를 주입해서 호출합니다.
2. **DbContext 수명**: Blazor Server의 Circuit 동시성 문제를 막기 위해 `IDbContextFactory<T>`를 주입받습니다. 메서드마다 아래처럼 만들고 바로 해제합니다.
   ```csharp
   await using var context = await dbContextFactory.CreateDbContextAsync(cancellationToken);
   ```
3. **조회**: `.AsNoTracking()`과 DTO 프로젝션(`Select`)을 기본으로 씁니다. 그리드는 `MudDataGrid`의 `ServerData`로 서버에서 페이징, 정렬, 필터링합니다.
4. **수정·삭제**: 데이터를 메모리에 불러오지 않는 `ExecuteUpdateAsync` / `ExecuteDeleteAsync`를 씁니다. 일괄 처리도 같습니다.
5. **매핑**: Fluent API(`IEntityTypeConfiguration<T>`)로 설정합니다. 값 객체는 `ComplexProperty`로, 반정형 데이터는 JSON 컬럼(`ToJson`)으로 매핑합니다.
6. **동시성**: `RowVersion`(`IsRowVersion`)을 두고 `DbUpdateConcurrencyException`을 처리합니다.
7. **오류·로그**: `ILogger`로 구조화된 로그를 남기고, 사용자에게는 `ISnackbar`로 친절한 한국어 메시지를 보여줍니다.
8. **코드 스타일**: Primary Constructor, file-scoped namespace, Nullable, Collection Expression 등 C# 14 문법을 씁니다.
9. **Dapper / SqlBulkCopy 사용 금지** (EF Core 전용 튜토리얼).

## 5. 공통 UI 규칙 (ui_ux.md 요약)

- UI는 **MudBlazor만** 씁니다. Bootstrap 클래스와 순수 HTML 폼 요소(`input`, `button`, `table` 등)는 쓰지 않습니다.
- 인라인 `style`은 쓰지 않습니다. MudBlazor 유틸리티 클래스(`pa-4`, `d-flex` 등)나 `wwwroot/app.css`를 씁니다.
- 색상, 폰트, 모서리는 `Themes/AppTheme.cs`의 `MudTheme` 한 곳에서만 정의합니다. 컴포넌트에서는 `Color.Primary` 같은 enum만 씁니다.
- 폰트는 **Pretendard**를 씁니다. 본문 16px, 굵기 400 이상, 줄 간격 1.6~1.7을 지킵니다.
- 레이아웃은 `MudLayout + MudAppBar + MudMainContent`로 구성합니다. 하단 고정 AppBar를 쓰면 `MudMainContent`에 `pb-12`를 줍니다.
- `MainLayout`에는 `MudThemeProvider`, `MudPopoverProvider`, `MudDialogProvider`, `MudSnackbarProvider`가 꼭 있어야 합니다.
- 화면 문구(라벨, 버튼, 오류 메시지)는 모두 한국어로 씁니다.

---

## 6. 프로젝트별 안내

### 6.1 clean_blazor_efcore — Clean Architecture

```mermaid
flowchart LR
    Web["CleanBlazorEfCore.Web<br/>(Blazor UI, Program.cs)"] --> App["CleanBlazorEfCore.Application<br/>(DTO, 서비스 인터페이스)"]
    Web --> Infra["CleanBlazorEfCore.Infrastructure<br/>(DbContext, Configurations, 서비스 구현)"]
    Infra --> App
    App --> Domain["CleanBlazorEfCore.Domain<br/>(Entities, Enums, ValueObjects)"]
    Infra --> Domain
```

| 경로 | 역할 |
|---|---|
| `src/CleanBlazorEfCore.Domain/` | `Category`, `Product`, `Customer` 엔티티, `ProductStatus`, 값 객체 `ProductPricing` |
| `src/CleanBlazorEfCore.Application/` | `DTOs/*`, `Interfaces/I*Service`, `Common/PagedResult` |
| `src/CleanBlazorEfCore.Infrastructure/` | `ApplicationDbContext`, `Configurations/*`, `Services/*`, `DependencyInjection.AddInfrastructureServices()`, `DatabaseInitializer` |
| `src/CleanBlazorEfCore.Web/` | 페이지, 다이얼로그(`Components/Dialogs`), 레이아웃, 테마 |
| `Directory.Build.props` | 공통 설정: `LangVersion 14.0`, Nullable, ImplicitUsings |

- **렌더 모드**: `App.razor`에서 `Routes`와 `HeadOutlet`에 전역으로 `InteractiveServerRenderMode(prerender: false)`를 지정합니다.
- **테이블**: `Categories`, `Products`, `TB_CUST`(고객: `CUST_ID`, `CUST_NM`, `PASSWD_HASH`)
- **화면**: `/` 대시보드, `/products`, `/categories`, `/customers`, `/about-efcore`
- **참고**: 고객 비밀번호는 `CustomerService`에서 salt 없는 SHA256으로 해시합니다. 실무에 쓰려면 `PasswordHasher<T>`나 PBKDF2로 바꿔야 합니다.

### 6.2 gemini38f — 단일 프로젝트 튜토리얼

| 경로 | 역할 |
|---|---|
| `Domain/Entities/` | `Product`, `Order`, `OrderItem`, `AuditLog`, 값 객체 `ShippingAddress`, `SupplierContact`, JSON 매핑 `ProductAttributes` |
| `Infrastructure/Data/` | `AppDbContext`, `Configurations/*`, `DbInitializer` |
| `Services/Interfaces`, `Services/Implementations` | `ProductService`, `OrderService`, `EfCoreFeatureService` |
| `Services/DTOs/` | `ProductDto`, `OrderDto`, `PagedResult`, `TutorialStatsDto` |
| `Components/Pages/` | 화면과 다이얼로그 (`.razor` + `.razor.cs` 코드 비하인드) |

- **렌더 모드**: 페이지와 다이얼로그마다 `@rendermode InteractiveServer`를 지정합니다.
- **테이블**: `Products`, `Orders`, `OrderItems`, `AuditLogs`
- **화면**: `/` 홈, `/products`, `/orders`, `/audit-logs`, `/efcore-lab`(EF Core 10 기능 실습)
- **EF Core 포인트**: `ComplexProperty`(배송지, 공급사 담당자), `ToJson()`(상품 속성), `ExecuteUpdate/Delete`, `BeginTransactionAsync`, RowVersion 동시성

### 6.3 opus55 — 실무형 업무 시스템

| 경로 | 역할 |
|---|---|
| `Domain/Common/AuditableEntity.cs` | 생성자, 수정자, 시각, Soft Delete(`ISoftDelete`) 공통 베이스 |
| `Domain/Entities/` | `CommonCode`, `Organization`(부서·사원), `Sales`(고객·상품·주문), `Identity` |
| `Domain/ValueObjects/` | `Address`, 고객 담당자, 상품 스펙 등 |
| `Infrastructure/Data/` | `AppDbContext`, `Configurations/{Master,Sales}Configurations.cs` |
| `Infrastructure/Data/Interceptors/AuditInterceptor.cs` | `SaveChangesInterceptor`. 감사 컬럼을 자동으로 채우고, Delete를 Soft Delete로 바꿈 |
| `Infrastructure/Data/Seed/` | `DataSeeder`, `SeedData`. 대량 시드 생성 (사원 210명, 고객 125개사, 주문 650건 등, 고정 난수 시드) |
| `Infrastructure/Identity/CurrentUserAccessor.cs` | 현재 사용자 확인 (`UserCircuitHandler`) |
| `Services/` | 공통코드, 부서, 사원, 고객, 상품, 주문, 대시보드 서비스, `Common/GridDtos.cs` |
| `Components/Layout/TopNavMenu.razor` | 상단 2단 드롭다운 메뉴 |

- **테이블**: `TB_COMM_CODE_GROUP`, `TB_COMM_CODE`, `TB_DEPT`, `TB_EMP`, `TB_CUSTOMER`, `TB_PRODUCT_CATEGORY`, `TB_PRODUCT`, `TB_ORDER`, `TB_ORDER_ITEM`, `TB_USER` 등 Identity 테이블
- **화면**: `/` 대시보드, `/master/codes`, `/master/departments`, `/master/employees`, `/sales/customers`, `/sales/products`, `/sales/orders`, `/tutorial/efcore10`, `/admin/seed`
- **EF Core 10 포인트**
  - 이름 있는 쿼리 필터: `HasQueryFilter(QueryFilterNames.SoftDelete, ...)`, `IgnoreQueryFilters`
  - `LeftJoin` 연산자 (부서장 사원 조인)
  - `ComplexProperty` + `ComplexCollection(...).ToJson()` (고객 담당자 JSON, 상품 스펙 JSON)
  - `HasComputedColumnSql`, RowVersion, `SaveChangesInterceptor`
- ⚠️ **확인 필요**: `App.razor`의 `<Routes />`와 대부분의 페이지에 Interactive 렌더 모드가 지정되어 있지 않습니다(`Counter.razor`만 지정됨). 버튼이나 그리드가 반응하지 않으면 `App.razor`의 `Routes`와 `HeadOutlet`에 `@rendermode="InteractiveServer"`를 지정하세요.

---

## 7. 개발 가이드

### 7.1 새 CRUD 메뉴 추가 순서

```mermaid
sequenceDiagram
    participant Dev as 개발자
    participant D as Domain
    participant I as Infrastructure
    participant S as Service
    participant U as UI(MudBlazor)
    Dev->>D: 1. 엔티티 / 값 객체 정의
    Dev->>I: 2. IEntityTypeConfiguration<T> 작성 + DbContext에 DbSet 추가
    Dev->>I: 3. 시드 데이터 추가 (선택)
    Dev->>S: 4. DTO + 서비스 인터페이스/구현 (AsNoTracking, ExecuteUpdate/Delete)
    Dev->>S: 5. Program.cs(또는 DependencyInjection.cs)에 AddScoped 등록
    Dev->>U: 6. 목록 페이지(MudDataGrid ServerData) + 다이얼로그(MudForm)
    Dev->>U: 7. NavMenu / TopNavMenu에 메뉴 추가
    Dev->>Dev: 8. 개발 DB 재생성 후 실행 확인, doc/result_*.md 기록
```

### 7.2 서비스 메서드 기본 형태

```csharp
public sealed class SampleService(IDbContextFactory<AppDbContext> dbFactory, ILogger<SampleService> logger) : ISampleService
{
    public async Task<PagedResult<SampleDto>> GetPagedAsync(SampleFilter filter, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var query = db.Samples.AsNoTracking();
        // 필터 → 카운트 → 정렬 → Skip/Take → Select(DTO)
        ...
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        return await db.Samples.Where(x => x.Id == id).ExecuteDeleteAsync(ct) > 0;
    }
}
```

> opus55에서 Soft Delete 대상 엔티티는 `ExecuteDeleteAsync`를 쓰면 **물리 삭제**됩니다. 인터셉터는 `SaveChanges`에만 적용되기 때문입니다. 논리 삭제를 하려면 `ExecuteUpdateAsync(s => s.SetProperty(x => x.IsDeleted, true))`를 쓰세요.

### 7.3 빌드 확인

```bash
dotnet build clean_blazor_efcore/CleanBlazorEfCore.slnx
dotnet build gemini38f/BlazorEfCoreTutorial.slnx
dotnet build opus55/BzEfCore.slnx
```

자동화 테스트 프로젝트는 아직 없습니다. 기능은 실행해서 직접 확인하고, 그 결과를 `doc/result_*.md`에 기록합니다.

---

## 8. 보안 체크리스트

- [ ] 연결 문자열과 비밀번호는 user-secrets나 환경변수로만 관리한다.
- [ ] `prompt.md`, `doc/*.md`에 접속 비밀번호, API Key, Token을 적지 않는다(`******`로 가린다).
- [ ] 시드 데이터에 실제 개인정보(이름, 전화번호, 이메일)를 넣지 않는다.
- [ ] 비밀번호는 salt를 쓰는 적응형 해시(PBKDF2, BCrypt, `PasswordHasher<T>`)로 저장한다.
- [ ] 운영 환경에서는 `EnableSensitiveDataLogging`을 끈다. opus55는 Development에서만 켜도록 되어 있다.
- [ ] 커밋하기 전에 `git grep -nIiE "password=|pwd="`로 확인한다.
