using BlazorEfCoreTutorial.Services.DTOs;
using BlazorEfCoreTutorial.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorEfCoreTutorial.Components.Pages.AuditLogs;

public partial class AuditLogList : ComponentBase
{
    [Inject] private IEfCoreFeatureService EfCoreFeatureService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;

    private IReadOnlyList<AuditLogDto> _logs = [];
    private bool _isLoading = true;

    protected override async Task OnInitializedAsync()
    {
        await LoadLogsAsync();
    }

    private async Task LoadLogsAsync()
    {
        _isLoading = true;
        try
        {
            _logs = await EfCoreFeatureService.GetRecentAuditLogsAsync(50);
        }
        catch (Exception ex)
        {
            Snackbar.Add($"로그 조회 실패: {ex.Message}", Severity.Error);
        }
        finally
        {
            _isLoading = false;
        }
    }

    private static Color GetChipColor(string opType) => opType switch
    {
        "ExecuteUpdateAsync" => Color.Warning,
        "ExecuteDeleteAsync" => Color.Error,
        "DatabaseSeed" => Color.Success,
        "ConcurrencyConflict" => Color.Primary,
        _ => Color.Info
    };
}
