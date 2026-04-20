using ReportingService.API.Enums;

namespace ReportingService.API.Models;

public class ApprovalSummary
{
    public int ApprovalSummaryId { get; set; }

    public int ApprovalId { get; set; }
    public string EntityType { get; set; } = null!;
    public int EntityId { get; set; }
    public string ApprovalType { get; set; } = null!;

    public int RequestedByUserId { get; set; }
    public string RequestedByUserName { get; set; } = null!;

    public ApprovalStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime LastSyncedAt { get; set; } = DateTime.UtcNow;
}
