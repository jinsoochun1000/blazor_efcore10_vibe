using CleanBlazorEfCore.Application.DTOs.Dashboard;
using CleanBlazorEfCore.Application.Interfaces;
using Microsoft.AspNetCore.Components;

namespace CleanBlazorEfCore.Web.Components.Pages;

public partial class Home : ComponentBase
{
    [Inject]
    private IDashboardService DashboardService { get; set; } = default!;

    private DashboardSummaryDto? _summary;
    private bool _loading = true;

    protected override async Task OnInitializedAsync()
    {
        _loading = true;
        try
        {
            _summary = await DashboardService.GetSummaryAsync();
        }
        finally
        {
            _loading = false;
        }
    }
}
