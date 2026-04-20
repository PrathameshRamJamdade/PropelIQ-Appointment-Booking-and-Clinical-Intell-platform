using ReportingService.API.Enums;

namespace ReportingService.API.Models;

public class AuditSummary
{
    public int AuditSummaryId { get; set; }

    public int AuditId { get; set; }
    public string AuditCode { get; set; } = null!;
    public string AuditName { get; set; } = null!;
    public string AuditType { get; set; } = null!;

    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = null!;

    public int CreatedByUserId { get; set; }
    public string CreatedByUserName { get; set; } = null!;

    public AuditStatus Status { get; set; }

    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    public int TotalObservations { get; set; }
    public int TotalActions { get; set; }
    public int ClosedActions { get; set; }

    public DateTime LastSyncedAt { get; set; } = DateTime.UtcNow;
}
