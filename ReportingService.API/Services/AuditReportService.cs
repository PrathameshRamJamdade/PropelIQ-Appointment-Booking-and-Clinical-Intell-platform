using ReportingService.API.DTOs;
using ReportingService.API.Enums;
using ReportingService.API.Models;
using ReportingService.API.Repositories.Interfaces;
using ReportingService.API.Services.Interfaces;

namespace ReportingService.API.Services;

public class AuditReportService : IAuditReportService
{
    private readonly IAuditSummaryRepository _repository;

    public AuditReportService(IAuditSummaryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<AuditSummaryDto>> GetAllAsync()
    {
        var summaries = await _repository.GetAllAsync();
        return summaries.Select(MapToDto);
    }

    public async Task<AuditSummaryDto?> GetByAuditIdAsync(int auditId)
    {
        var summary = await _repository.GetByAuditIdAsync(auditId);
        return summary == null ? null : MapToDto(summary);
    }

    public async Task<IEnumerable<AuditSummaryDto>> GetByStatusAsync(AuditStatus status)
    {
        var summaries = await _repository.GetByStatusAsync(status);
        return summaries.Select(MapToDto);
    }

    public async Task<IEnumerable<AuditSummaryDto>> GetByDepartmentIdAsync(int departmentId)
    {
        var summaries = await _repository.GetByDepartmentIdAsync(departmentId);
        return summaries.Select(MapToDto);
    }

    public async Task<IEnumerable<AuditSummaryDto>> GetByCreatedByUserIdAsync(int userId)
    {
        var summaries = await _repository.GetByCreatedByUserIdAsync(userId);
        return summaries.Select(MapToDto);
    }

    public async Task<AuditSummaryDto> UpsertAsync(AuditSummaryDto dto)
    {
        var model = MapToModel(dto);
        var result = await _repository.UpsertAsync(model);
        return MapToDto(result);
    }

    // ── Mappers ──────────────────────────────────────────────────────────────

    private static AuditSummaryDto MapToDto(AuditSummary a) => new()
    {
        AuditId = a.AuditId,
        AuditCode = a.AuditCode,
        AuditName = a.AuditName,
        AuditType = a.AuditType,
        DepartmentName = a.DepartmentName,
        CreatedByUserName = a.CreatedByUserName,
        Status = a.Status.ToString(),
        StartDate = a.StartDate,
        EndDate = a.EndDate,
        TotalObservations = a.TotalObservations,
        TotalActions = a.TotalActions,
        ClosedActions = a.ClosedActions
    };

    private static AuditSummary MapToModel(AuditSummaryDto dto) => new()
    {
        AuditId = dto.AuditId,
        AuditCode = dto.AuditCode,
        AuditName = dto.AuditName,
        AuditType = dto.AuditType,
        DepartmentName = dto.DepartmentName,
        CreatedByUserName = dto.CreatedByUserName,
        Status = Enum.Parse<AuditStatus>(dto.Status),
        StartDate = dto.StartDate,
        EndDate = dto.EndDate,
        TotalObservations = dto.TotalObservations,
        TotalActions = dto.TotalActions,
        ClosedActions = dto.ClosedActions
    };
}
