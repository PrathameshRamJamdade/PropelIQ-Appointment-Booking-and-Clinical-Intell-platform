namespace ReportingService.API.DTOs;

public class ObservationSummaryDto
{
    public int ObservationId { get; set; }
    public int AuditId { get; set; }
    public string AuditName { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Severity { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateOnly? DueDate { get; set; }
}
