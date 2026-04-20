using ReportingService.API.Enums;
using ReportingService.API.Models;

namespace ReportingService.API.Repositories.Interfaces;

public interface IAuditSummaryRepository
{
    // Get all audit summaries
    Task<IEnumerable<AuditSummary>> GetAllAsync();

    // Get by internal summary ID
    Task<AuditSummary?> GetByIdAsync(int auditSummaryId);

    // Get by original AuditId from AuditService
    Task<AuditSummary?> GetByAuditIdAsync(int auditId);

    // Filter by status
    Task<IEnumerable<AuditSummary>> GetByStatusAsync(AuditStatus status);

    // Filter by department
    Task<IEnumerable<AuditSummary>> GetByDepartmentIdAsync(int departmentId);

    // Filter by auditor (created by)
    Task<IEnumerable<AuditSummary>> GetByCreatedByUserIdAsync(int userId);

    // Upsert — insert or update when synced from AuditService
    Task<AuditSummary> UpsertAsync(AuditSummary auditSummary);
}
