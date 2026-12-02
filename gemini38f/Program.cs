using BlazorEfCoreTutorial.Components;
using BlazorEfCoreTutorial.Infrastructure.Data;
using BlazorEfCoreTutorial.Services.Implementations;
using BlazorEfCoreTutorial.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// MudBlazor 서비스 등록
builder.Services.AddMudServices();

// EF Core 10 DbContextFactory 등록 (Blazor Server 동시성 충돌 방지 및 메서드 수명주기 팩토리)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("연결 문자열 'DefaultConnection'이 설정되지 않았습니다.");

builder.Services.AddDbContextFactory<AppDbContext>(options =>
{
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorNumbersToAdd: null);
    });
});

// 비즈니스 서비스 계층 등록
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IEfCoreFeatureService, EfCoreFeatureService>();

// Blazor 컴포넌트 서비스 등록
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// DB 스키마 생성 및 초기 시드 데이터 공급
using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        await DbInitializer.InitializeAsync(factory, logger);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "애플리케이션 시작 시 데이터베이스 초기화 중 예외 발생");
    }
}

// HTTP 파이프라인 구성
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
