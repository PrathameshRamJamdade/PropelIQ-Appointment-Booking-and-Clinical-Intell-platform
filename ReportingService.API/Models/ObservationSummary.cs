using ReportingService.API.Enums;

namespace ReportingService.API.Models;

public class ObservationSummary
{
    public int ObservationSummaryId { get; set; }

    public int ObservationId { get; set; }
    public int AuditId { get; set; }
    public string AuditName { get; set; } = null!;

    public string Title { get; set; } = null!;
    public ObservationSeverity Severity { get; set; }
    public ObservationStatus Status { get; set; }

    public DateOnly? DueDate { get; set; }

    public DateTime LastSyncedAt { get; set; } = DateTime.UtcNow;
}
