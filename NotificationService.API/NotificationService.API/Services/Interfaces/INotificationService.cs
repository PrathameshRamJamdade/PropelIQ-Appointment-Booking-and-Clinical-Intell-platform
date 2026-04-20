using NotificationService.API.DTOs;
using NotificationService.API.Enums;

namespace NotificationService.API.Services.Interfaces;

public interface INotificationService
{
    // Create a single notification (called when approval event is triggered)
    Task<NotificationResponseDto> CreateNotificationAsync(CreateNotificationDto dto);

    // Create notifications for multiple recipients at once (e.g. notify all auditors on audit)
    Task<IEnumerable<NotificationResponseDto>> CreateBulkNotificationsAsync(IEnumerable<CreateNotificationDto> dtos);

    // Get a single notification by ID
    Task<NotificationResponseDto?> GetByIdAsync(int notificationId);

    // Get all notifications for a user (inbox)
    Task<IEnumerable<NotificationResponseDto>> GetByUserIdAsync(int recipientUserId);

    // Get only unread notifications for a user
    Task<IEnumerable<NotificationResponseDto>> GetUnreadByUserIdAsync(int recipientUserId);

    // Get notifications triggered by a specific entity
    Task<IEnumerable<NotificationResponseDto>> GetByEntityAsync(EntityType entityType, int entityId);

    // Mark a single notification as read
    Task<NotificationResponseDto?> MarkAsReadAsync(int notificationId);

    // Mark all notifications of a user as read
    Task MarkAllAsReadAsync(int recipientUserId);

    // Get unread count for badge display
    Task<int> GetUnreadCountAsync(int recipientUserId);

    // Delete a notification
    Task<bool> DeleteAsync(int notificationId);
}
