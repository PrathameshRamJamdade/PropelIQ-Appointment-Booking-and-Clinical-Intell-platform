using NotificationService.API.Enums;
using NotificationService.API.Models;

namespace NotificationService.API.Repositories.Interfaces;

public interface INotificationRepository
{
    // Create
    Task<Notification> CreateAsync(Notification notification);

    // Get by ID
    Task<Notification?> GetByIdAsync(int notificationId);

    // Get all notifications for a specific user
    Task<IEnumerable<Notification>> GetByUserIdAsync(int recipientUserId);

    // Get only unread notifications for a user
    Task<IEnumerable<Notification>> GetUnreadByUserIdAsync(int recipientUserId);

    // Get notifications by entity (e.g. all alerts for AuditId=5)
    Task<IEnumerable<Notification>> GetByEntityAsync(EntityType entityType, int entityId);

    // Mark a single notification as read
    Task<Notification?> MarkAsReadAsync(int notificationId);

    // Mark all notifications of a user as read
    Task MarkAllAsReadAsync(int recipientUserId);

    // Get unread count for a user (for badge display)
    Task<int> GetUnreadCountAsync(int recipientUserId);

    // Delete a notification
    Task<bool> DeleteAsync(int notificationId);
}
