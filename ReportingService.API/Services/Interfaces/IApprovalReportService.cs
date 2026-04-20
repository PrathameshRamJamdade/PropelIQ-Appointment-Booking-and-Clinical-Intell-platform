using ReportingService.API.DTOs;
using ReportingService.API.Enums;

namespace ReportingService.API.Services.Interfaces;

public interface IApprovalReportService
{
    Task<IEnumerable<ApprovalSummaryDto>> GetAllAsync();

    Task<ApprovalSummaryDto?> GetByApprovalIdAsync(int approvalId);

    Task<IEnumerable<ApprovalSummaryDto>> GetByEntityAsync(string entityType, int entityId);

    Task<IEnumerable<ApprovalSummaryDto>> GetByStatusAsync(ApprovalStatus status);

    Task<IEnumerable<ApprovalSummaryDto>> GetByRequestedByUserIdAsync(int userId);

    Task<int> GetPendingCountAsync();

    Task<ApprovalSummaryDto> UpsertAsync(ApprovalSummaryDto dto);
}
