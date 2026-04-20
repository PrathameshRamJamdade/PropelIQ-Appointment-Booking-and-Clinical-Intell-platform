using ReportingService.API.Enums;
using ReportingService.API.Models;

namespace ReportingService.API.Repositories.Interfaces;

public interface IObservationSummaryRepository
{
    Task<IEnumerable<ObservationSummary>> GetAllAsync();

    Task<ObservationSummary?> GetByIdAsync(int observationSummaryId);

    Task<ObservationSummary?> GetByObservationIdAsync(int observationId);

    // All observations under a specific audit
    Task<IEnumerable<ObservationSummary>> GetByAuditIdAsync(int auditId);

    // Filter by severity (e.g. Critical / High)
    Task<IEnumerable<ObservationSummary>> GetBySeverityAsync(ObservationSeverity severity);

    // Filter by status
    Task<IEnumerable<ObservationSummary>> GetByStatusAsync(ObservationStatus status);

    // Overdue observations (DueDate < today and not Closed)
    Task<IEnumerable<ObservationSummary>> GetOverdueAsync();

    Task<ObservationSummary> UpsertAsync(ObservationSummary observationSummary);
}
