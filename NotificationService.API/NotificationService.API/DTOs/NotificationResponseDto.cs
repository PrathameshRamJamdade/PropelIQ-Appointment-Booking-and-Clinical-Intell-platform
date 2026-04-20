using NotificationService.API.Enums;

namespace NotificationService.API.DTOs;

public class NotificationResponseDto
{
    public int NotificationId { get; set; }
    public int RecipientUserId { get; set; }
    public string Type { get; set; } = null!;
    public string EntityType { get; set; } = null!;
    public int EntityId { get; set; }
    public string Message { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
}
