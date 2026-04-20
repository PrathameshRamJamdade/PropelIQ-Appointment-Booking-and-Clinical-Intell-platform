using NotificationService.API.Enums;

namespace NotificationService.API.Models;

public class Notification
{
    public int NotificationId { get; set; }

    // Who receives this notification
    public int RecipientUserId { get; set; }

    public NotificationType Type { get; set; }

    // Which entity triggered it (Audit / Observation / Action)
    public EntityType EntityType { get; set; }
    public int EntityId { get; set; }

    public string Message { get; set; } = null!;

    public NotificationStatus Status { get; set; } = NotificationStatus.Unread;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
}
