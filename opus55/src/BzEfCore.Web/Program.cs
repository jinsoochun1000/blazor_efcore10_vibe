using BzEfCore.Web.Components;
using BzEfCore.Web.Infrastructure.Data;
using BzEfCore.Web.Infrastructure.Data.Interceptors;
using BzEfCore.Web.Infrastructure.Data.Seed;
using BzEfCore.Web.Infrastructure.Identity;
using BzEfCore.Web.Services;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. 기본 인프라 서비스
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CurrentUserAccessor>();
builder.Services.AddScoped<ICurrentUserAccessor>(sp => sp.GetRequiredService<CurrentUserAccessor>());
builder.Services.AddScoped<CircuitHandler, UserCircuitHandler>();
builder.Services.AddScoped<AuditInterceptor>();

// 2. EF Core 10 IDbContextFactory 구성 (SQL Server 2022)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection 이 설정되지 않았습니다.");

builder.Services.AddDbContextFactory<AppDbContext>((sp, options) =>
{
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null);
        sqlOptions.CommandTimeout(60);
    });

    // SaveChanges 감사 인터셉터 주입
    var auditInterceptor = sp.GetRequiredService<AuditInterceptor>();
    options.AddInterceptors(auditInterceptor);

    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
        options.EnableDetailedErrors();
    }
}, ServiceLifetime.Scoped);

// 3. 비즈니스 서비스 계층 등록
builder.Services.AddScoped<DataSeeder>();
builder.Services.AddScoped<ICommonCodeService, CommonCodeService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

// 4. MudBlazor UI 서비스 등록
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = MudBlazor.Defaults.Classes.Position.TopRight;
    config.SnackbarConfiguration.PreventDuplicates = false;
    config.SnackbarConfiguration.NewestOnTop = true;
    config.SnackbarConfiguration.ShowCloseIcon = true;
    config.SnackbarConfiguration.VisibleStateDuration = 3000;
    config.SnackbarConfiguration.HideTransitionDuration = 200;
    config.SnackbarConfiguration.ShowTransitionDuration = 200;
});

// 5. Razor Components & Interactive Server
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// 6. 애플리케이션 시작 시 DB 마이그레이션 및 대량 기초 데이터 시딩 실행
using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        logger.LogInformation("데이터베이스 초기화 및 시딩 점검 시작...");
        await seeder.SeedAllAsync(forceRecreate: false);
        logger.LogInformation("데이터베이스 초기화 완료.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "데이터베이스 초기화 및 시딩 중 오류가 발생했습니다.");
    }
}

// 7. HTTP 요청 파이프라인 구성
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
