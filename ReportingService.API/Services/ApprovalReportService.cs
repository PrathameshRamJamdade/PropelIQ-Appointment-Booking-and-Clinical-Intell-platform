using ReportingService.API.DTOs;
using ReportingService.API.Enums;
using ReportingService.API.Models;
using ReportingService.API.Repositories.Interfaces;
using ReportingService.API.Services.Interfaces;

namespace ReportingService.API.Services;

public class ApprovalReportService : IApprovalReportService
{
    private readonly IApprovalSummaryRepository _repository;

    public ApprovalReportService(IApprovalSummaryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ApprovalSummaryDto>> GetAllAsync()
    {
        var summaries = await _repository.GetAllAsync();
        return summaries.Select(MapToDto);
    }

    public async Task<ApprovalSummaryDto?> GetByApprovalIdAsync(int approvalId)
    {
        var summary = await _repository.GetByApprovalIdAsync(approvalId);
        return summary == null ? null : MapToDto(summary);
    }

    public async Task<IEnumerable<ApprovalSummaryDto>> GetByEntityAsync(string entityType, int entityId)
    {
        var summaries = await _repository.GetByEntityAsync(entityType, entityId);
        return summaries.Select(MapToDto);
    }

    public async Task<IEnumerable<ApprovalSummaryDto>> GetByStatusAsync(ApprovalStatus status)
    {
        var summaries = await _repository.GetByStatusAsync(status);
        return summaries.Select(MapToDto);
    }

    public async Task<IEnumerable<ApprovalSummaryDto>> GetByRequestedByUserIdAsync(int userId)
    {
        var summaries = await _repository.GetByRequestedByUserIdAsync(userId);
        return summaries.Select(MapToDto);
    }

    public async Task<int> GetPendingCountAsync()
    {
        return await _repository.GetPendingCountAsync();
    }

    public async Task<ApprovalSummaryDto> UpsertAsync(ApprovalSummaryDto dto)
    {
        var model = MapToModel(dto);
        var result = await _repository.UpsertAsync(model);
        return MapToDto(result);
    }

    // ── Mappers ──────────────────────────────────────────────────────────────

    private static ApprovalSummaryDto MapToDto(ApprovalSummary a) => new()
    {
        ApprovalId = a.ApprovalId,
        EntityType = a.EntityType,
        EntityId = a.EntityId,
        ApprovalType = a.ApprovalType,
        RequestedByUserName = a.RequestedByUserName,
        Status = a.Status.ToString(),
        CreatedAt = a.CreatedAt
    };

    private static ApprovalSummary MapToModel(ApprovalSummaryDto dto) => new()
    {
        ApprovalId = dto.ApprovalId,
        EntityType = dto.EntityType,
        EntityId = dto.EntityId,
        ApprovalType = dto.ApprovalType,
        RequestedByUserName = dto.RequestedByUserName,
        Status = Enum.Parse<ApprovalStatus>(dto.Status),
        CreatedAt = dto.CreatedAt
    };
}
