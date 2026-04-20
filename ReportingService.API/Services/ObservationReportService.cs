using ReportingService.API.DTOs;
using ReportingService.API.Enums;
using ReportingService.API.Models;
using ReportingService.API.Repositories.Interfaces;
using ReportingService.API.Services.Interfaces;

namespace ReportingService.API.Services;

public class ObservationReportService : IObservationReportService
{
    private readonly IObservationSummaryRepository _repository;

    public ObservationReportService(IObservationSummaryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ObservationSummaryDto>> GetAllAsync()
    {
        var summaries = await _repository.GetAllAsync();
        return summaries.Select(MapToDto);
    }

    public async Task<ObservationSummaryDto?> GetByObservationIdAsync(int observationId)
    {
        var summary = await _repository.GetByObservationIdAsync(observationId);
        return summary == null ? null : MapToDto(summary);
    }

    public async Task<IEnumerable<ObservationSummaryDto>> GetByAuditIdAsync(int auditId)
    {
        var summaries = await _repository.GetByAuditIdAsync(auditId);
        return summaries.Select(MapToDto);
    }

    public async Task<IEnumerable<ObservationSummaryDto>> GetBySeverityAsync(ObservationSeverity severity)
    {
        var summaries = await _repository.GetBySeverityAsync(severity);
        return summaries.Select(MapToDto);
    }

    public async Task<IEnumerable<ObservationSummaryDto>> GetByStatusAsync(ObservationStatus status)
    {
        var summaries = await _repository.GetByStatusAsync(status);
        return summaries.Select(MapToDto);
    }

    public async Task<IEnumerable<ObservationSummaryDto>> GetOverdueAsync()
    {
        var summaries = await _repository.GetOverdueAsync();
        return summaries.Select(MapToDto);
    }

    public async Task<ObservationSummaryDto> UpsertAsync(ObservationSummaryDto dto)
    {
        var model = MapToModel(dto);
        var result = await _repository.UpsertAsync(model);
        return MapToDto(result);
    }

    // ── Mappers ──────────────────────────────────────────────────────────────

    private static ObservationSummaryDto MapToDto(ObservationSummary o) => new()
    {
        ObservationId = o.ObservationId,
        AuditId = o.AuditId,
        AuditName = o.AuditName,
        Title = o.Title,
        Severity = o.Severity.ToString(),
        Status = o.Status.ToString(),
        DueDate = o.DueDate
    };

    private static ObservationSummary MapToModel(ObservationSummaryDto dto) => new()
    {
        ObservationId = dto.ObservationId,
        AuditId = dto.AuditId,
        AuditName = dto.AuditName,
        Title = dto.Title,
        Severity = Enum.Parse<ObservationSeverity>(dto.Severity),
        Status = Enum.Parse<ObservationStatus>(dto.Status),
        DueDate = dto.DueDate
    };
}
