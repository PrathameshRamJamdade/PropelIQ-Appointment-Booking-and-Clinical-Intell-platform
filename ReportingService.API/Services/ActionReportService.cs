using ReportingService.API.DTOs;
using ReportingService.API.Enums;
using ReportingService.API.Models;
using ReportingService.API.Repositories.Interfaces;
using ReportingService.API.Services.Interfaces;

namespace ReportingService.API.Services;

public class ActionReportService : IActionReportService
{
    private readonly IActionSummaryRepository _repository;

    public ActionReportService(IActionSummaryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ActionSummaryDto>> GetAllAsync()
    {
        var summaries = await _repository.GetAllAsync();
        return summaries.Select(MapToDto);
    }

    public async Task<ActionSummaryDto?> GetByActionIdAsync(int actionId)
    {
        var summary = await _repository.GetByActionIdAsync(actionId);
        return summary == null ? null : MapToDto(summary);
    }

    public async Task<IEnumerable<ActionSummaryDto>> GetByObservationIdAsync(int observationId)
    {
        var summaries = await _repository.GetByObservationIdAsync(observationId);
        return summaries.Select(MapToDto);
    }

    public async Task<IEnumerable<ActionSummaryDto>> GetByAuditIdAsync(int auditId)
    {
        var summaries = await _repository.GetByAuditIdAsync(auditId);
        return summaries.Select(MapToDto);
    }

    public async Task<IEnumerable<ActionSummaryDto>> GetByAssignedUserIdAsync(int userId)
    {
        var summaries = await _repository.GetByAssignedUserIdAsync(userId);
        return summaries.Select(MapToDto);
    }

    public async Task<IEnumerable<ActionSummaryDto>> GetByStatusAsync(ActionStatus status)
    {
        var summaries = await _repository.GetByStatusAsync(status);
        return summaries.Select(MapToDto);
    }

    public async Task<IEnumerable<ActionSummaryDto>> GetOverdueAsync()
    {
        var summaries = await _repository.GetOverdueAsync();
        return summaries.Select(MapToDto);
    }

    public async Task<ActionSummaryDto> UpsertAsync(ActionSummaryDto dto)
    {
        var model = MapToModel(dto);
        var result = await _repository.UpsertAsync(model);
        return MapToDto(result);
    }

    // ── Mappers ──────────────────────────────────────────────────────────────

    private static ActionSummaryDto MapToDto(ActionSummary a) => new()
    {
        ActionId = a.ActionId,
        ObservationId = a.ObservationId,
        AuditId = a.AuditId,
        ActionDescription = a.ActionDescription,
        AssignedToUserName = a.AssignedToUserName,
        Status = a.Status.ToString(),
        DueDate = a.DueDate
    };

    private static ActionSummary MapToModel(ActionSummaryDto dto) => new()
    {
        ActionId = dto.ActionId,
        ObservationId = dto.ObservationId,
        AuditId = dto.AuditId,
        ActionDescription = dto.ActionDescription,
        AssignedToUserName = dto.AssignedToUserName,
        Status = Enum.Parse<ActionStatus>(dto.Status),
        DueDate = dto.DueDate
    };
}
