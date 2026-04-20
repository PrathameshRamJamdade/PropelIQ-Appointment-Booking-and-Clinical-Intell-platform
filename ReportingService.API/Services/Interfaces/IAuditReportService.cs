using ReportingService.API.DTOs;
using ReportingService.API.Enums;

namespace ReportingService.API.Services.Interfaces;

public interface IAuditReportService
{
    Task<IEnumerable<AuditSummaryDto>> GetAllAsync();

    Task<AuditSummaryDto?> GetByAuditIdAsync(int auditId);

    Task<IEnumerable<AuditSummaryDto>> GetByStatusAsync(AuditStatus status);

    Task<IEnumerable<AuditSummaryDto>> GetByDepartmentIdAsync(int departmentId);

    Task<IEnumerable<AuditSummaryDto>> GetByCreatedByUserIdAsync(int userId);

    // Called when AuditService pushes an update to ReportingService
    Task<AuditSummaryDto> UpsertAsync(AuditSummaryDto dto);
}
