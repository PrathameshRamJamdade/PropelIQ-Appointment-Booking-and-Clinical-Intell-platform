namespace ReportingService.API.DTOs;

public class ActionSummaryDto
{
    public int ActionId { get; set; }
    public int ObservationId { get; set; }
    public int AuditId { get; set; }
    public string ActionDescription { get; set; } = null!;
    public string AssignedToUserName { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateOnly? DueDate { get; set; }
}
