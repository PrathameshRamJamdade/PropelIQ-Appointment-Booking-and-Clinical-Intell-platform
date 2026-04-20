using ReportingService.API.Enums;
using ReportingService.API.Models;

namespace ReportingService.API.Repositories.Interfaces;

public interface IApprovalSummaryRepository
{
    Task<IEnumerable<ApprovalSummary>> GetAllAsync();

    Task<ApprovalSummary?> GetByIdAsync(int approvalSummaryId);

    Task<ApprovalSummary?> GetByApprovalIdAsync(int approvalId);

    // All approvals for a specific entity (e.g. all approvals for AuditId=5)
    Task<IEnumerable<ApprovalSummary>> GetByEntityAsync(string entityType, int entityId);

    // Filter by status (Pending / Approved / Rejected)
    Task<IEnumerable<ApprovalSummary>> GetByStatusAsync(ApprovalStatus status);

    // All approvals requested by a specific user
    Task<IEnumerable<ApprovalSummary>> GetByRequestedByUserIdAsync(int userId);

    // Count of pending approvals (for dashboard badge)
    Task<int> GetPendingCountAsync();

    Task<ApprovalSummary> UpsertAsync(ApprovalSummary approvalSummary);
}
