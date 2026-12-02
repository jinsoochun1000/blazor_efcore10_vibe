using CleanBlazorEfCore.Infrastructure;
using CleanBlazorEfCore.Infrastructure.Data;
using CleanBlazorEfCore.Web.Components;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. MudBlazor 서비스 등록 (ui_ux.md 규칙 준수)
builder.Services.AddMudServices();

// 2. 인프라스트럭처 및 EF Core 10 IDbContextFactory, 비즈니스 서비스 등록
builder.Services.AddInfrastructureServices(builder.Configuration);

// 3. Blazor 컴포넌트 등록
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// 4. 데이터베이스 및 데모 데이터 자동 초기화 (EnsureCreatedAsync & Seed)
await DatabaseInitializer.InitializeAsync(app.Services);

// HTTP 파이프라인 구성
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
