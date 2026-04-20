using ReportingService.API.DTOs;
using ReportingService.API.Enums;

namespace ReportingService.API.Services.Interfaces;

public interface IActionReportService
{
    Task<IEnumerable<ActionSummaryDto>> GetAllAsync();

    Task<ActionSummaryDto?> GetByActionIdAsync(int actionId);

    Task<IEnumerable<ActionSummaryDto>> GetByObservationIdAsync(int observationId);

    Task<IEnumerable<ActionSummaryDto>> GetByAuditIdAsync(int auditId);

    Task<IEnumerable<ActionSummaryDto>> GetByAssignedUserIdAsync(int userId);

    Task<IEnumerable<ActionSummaryDto>> GetByStatusAsync(ActionStatus status);

    Task<IEnumerable<ActionSummaryDto>> GetOverdueAsync();

    Task<ActionSummaryDto> UpsertAsync(ActionSummaryDto dto);
}
