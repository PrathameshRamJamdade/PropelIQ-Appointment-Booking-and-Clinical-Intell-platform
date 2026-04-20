using ReportingService.API.Enums;
using ReportingService.API.Models;

namespace ReportingService.API.Repositories.Interfaces;

public interface IActionSummaryRepository
{
    Task<IEnumerable<ActionSummary>> GetAllAsync();

    Task<ActionSummary?> GetByIdAsync(int actionSummaryId);

    Task<ActionSummary?> GetByActionIdAsync(int actionId);

    // All actions under a specific observation
    Task<IEnumerable<ActionSummary>> GetByObservationIdAsync(int observationId);

    // All actions under a specific audit
    Task<IEnumerable<ActionSummary>> GetByAuditIdAsync(int auditId);

    // All actions assigned to a specific user
    Task<IEnumerable<ActionSummary>> GetByAssignedUserIdAsync(int userId);

    // Filter by status
    Task<IEnumerable<ActionSummary>> GetByStatusAsync(ActionStatus status);

    // Overdue actions (DueDate < today and not Closed)
    Task<IEnumerable<ActionSummary>> GetOverdueAsync();

    Task<ActionSummary> UpsertAsync(ActionSummary actionSummary);
}
