namespace ReportingService.API.DTOs;

public class DashboardSummaryDto
{
    // Audit counts by status
    public int TotalAudits { get; set; }
    public int AuditsInProgress { get; set; }
    public int AuditsCompleted { get; set; }
    public int AuditsPendingApproval { get; set; }

    // Observation counts by severity
    public int TotalObservations { get; set; }
    public int CriticalObservations { get; set; }
    public int HighObservations { get; set; }

    // Action counts by status
    public int TotalActions { get; set; }
    public int OpenActions { get; set; }
    public int ClosedActions { get; set; }
    public int OverdueActions { get; set; }

    // Approval counts
    public int PendingApprovals { get; set; }
}
