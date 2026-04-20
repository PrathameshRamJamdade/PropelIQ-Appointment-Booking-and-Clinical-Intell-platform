using ReportingService.API.DTOs;

namespace ReportingService.API.Services.Interfaces;

public interface IDashboardService
{
    // Returns aggregated counts across all entities for the main dashboard panel
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();
}
