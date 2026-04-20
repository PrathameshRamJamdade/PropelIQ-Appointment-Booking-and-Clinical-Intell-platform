using NotificationService.API.Enums;

namespace NotificationService.API.DTOs;

public class CreateNotificationDto
{
    public int RecipientUserId { get; set; }
    public NotificationType Type { get; set; }
    public EntityType EntityType { get; set; }
    public int EntityId { get; set; }
    public string Message { get; set; } = null!;
}
