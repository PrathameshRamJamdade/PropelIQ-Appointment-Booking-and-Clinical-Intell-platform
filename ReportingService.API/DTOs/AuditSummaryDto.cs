namespace ReportingService.API.DTOs;

public class AuditSummaryDto
{
    public int AuditId { get; set; }
    public string AuditCode { get; set; } = null!;
    public string AuditName { get; set; } = null!;
    public string AuditType { get; set; } = null!;
    public string DepartmentName { get; set; } = null!;
    public string CreatedByUserName { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public int TotalObservations { get; set; }
    public int TotalActions { get; set; }
    public int ClosedActions { get; set; }
}
