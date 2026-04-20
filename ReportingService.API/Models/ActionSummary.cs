using ReportingService.API.Enums;

namespace ReportingService.API.Models;

public class ActionSummary
{
    public int ActionSummaryId { get; set; }

    public int ActionId { get; set; }
    public int ObservationId { get; set; }
    public int AuditId { get; set; }

    public string ActionDescription { get; set; } = null!;

    public int AssignedToUserId { get; set; }
    public string AssignedToUserName { get; set; } = null!;

    public ActionStatus Status { get; set; }

    public DateOnly? DueDate { get; set; }

    public DateTime LastSyncedAt { get; set; } = DateTime.UtcNow;
}
