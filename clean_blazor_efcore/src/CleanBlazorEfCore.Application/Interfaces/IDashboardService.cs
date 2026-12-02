using CleanBlazorEfCore.Application.DTOs.Dashboard;

namespace CleanBlazorEfCore.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}
