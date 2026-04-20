namespace ReportingService.API.DTOs;

public class ApprovalSummaryDto
{
    public int ApprovalId { get; set; }
    public string EntityType { get; set; } = null!;
    public int EntityId { get; set; }
    public string ApprovalType { get; set; } = null!;
    public string RequestedByUserName { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
