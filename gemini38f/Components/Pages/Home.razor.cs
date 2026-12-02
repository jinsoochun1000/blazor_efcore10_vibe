using BlazorEfCoreTutorial.Services.DTOs;
using BlazorEfCoreTutorial.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorEfCoreTutorial.Components.Pages;

public partial class Home : ComponentBase
{
    [Inject] private IEfCoreFeatureService EfCoreFeatureService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;

    private TutorialStatsDto _stats = new();
    private IReadOnlyList<AuditLogDto> _recentLogs = [];
    private bool _isLoading = true;

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        _isLoading = true;
        try
        {
            _stats = await EfCoreFeatureService.GetDashboardStatsAsync();
            _recentLogs = await EfCoreFeatureService.GetRecentAuditLogsAsync(6);
        }
        catch (Exception ex)
        {
            Snackbar.Add($"데이터 로드 중 오류: {ex.Message}", Severity.Error);
        }
        finally
        {
            _isLoading = false;
        }
    }

    private async Task RefreshStatsAsync()
    {
        await LoadDataAsync();
        Snackbar.Add("대시보드 통계가 갱신되었습니다.", Severity.Success);
    }

    private static Color GetChipColor(string operationType) => operationType switch
    {
        "ExecuteUpdateAsync" => Color.Warning,
        "ExecuteDeleteAsync" => Color.Error,
        "DatabaseSeed" => Color.Success,
        "ConcurrencyConflict" => Color.Primary,
        _ => Color.Info
    };
}
