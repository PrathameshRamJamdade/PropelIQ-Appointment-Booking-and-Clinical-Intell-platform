using ReportingService.API.DTOs;
using ReportingService.API.Enums;

namespace ReportingService.API.Services.Interfaces;

public interface IObservationReportService
{
    Task<IEnumerable<ObservationSummaryDto>> GetAllAsync();

    Task<ObservationSummaryDto?> GetByObservationIdAsync(int observationId);

    Task<IEnumerable<ObservationSummaryDto>> GetByAuditIdAsync(int auditId);

    Task<IEnumerable<ObservationSummaryDto>> GetBySeverityAsync(ObservationSeverity severity);

    Task<IEnumerable<ObservationSummaryDto>> GetByStatusAsync(ObservationStatus status);

    Task<IEnumerable<ObservationSummaryDto>> GetOverdueAsync();

    Task<ObservationSummaryDto> UpsertAsync(ObservationSummaryDto dto);
}
