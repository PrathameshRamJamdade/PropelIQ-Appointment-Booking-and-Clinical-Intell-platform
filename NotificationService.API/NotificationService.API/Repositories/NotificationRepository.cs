using Microsoft.EntityFrameworkCore;
using NotificationService.API.Data;
using NotificationService.API.Enums;
using NotificationService.API.Models;
using NotificationService.API.Repositories.Interfaces;

namespace NotificationService.API.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly NotificationDbContext _context;

    public NotificationRepository(NotificationDbContext context)
    {
        _context = context;
    }

    public async Task<Notification> CreateAsync(Notification notification)
    {
        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();
        return notification;
    }

    public async Task<Notification?> GetByIdAsync(int notificationId)
    {
        return await _context.Notifications
            .FirstOrDefaultAsync(n => n.NotificationId == notificationId);
    }

    public async Task<IEnumerable<Notification>> GetByUserIdAsync(int recipientUserId)
    {
        return await _context.Notifications
            .Where(n => n.RecipientUserId == recipientUserId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Notification>> GetUnreadByUserIdAsync(int recipientUserId)
    {
        return await _context.Notifications
            .Where(n => n.RecipientUserId == recipientUserId && n.Status == NotificationStatus.Unread)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Notification>> GetByEntityAsync(EntityType entityType, int entityId)
    {
        return await _context.Notifications
            .Where(n => n.EntityType == entityType && n.EntityId == entityId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<Notification?> MarkAsReadAsync(int notificationId)
    {
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.NotificationId == notificationId);

        if (notification == null) return null;

        notification.Status = NotificationStatus.Read;
        notification.ReadAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return notification;
    }

    public async Task MarkAllAsReadAsync(int recipientUserId)
    {
        var unread = await _context.Notifications
            .Where(n => n.RecipientUserId == recipientUserId && n.Status == NotificationStatus.Unread)
            .ToListAsync();

        foreach (var notification in unread)
        {
            notification.Status = NotificationStatus.Read;
            notification.ReadAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    public async Task<int> GetUnreadCountAsync(int recipientUserId)
    {
        return await _context.Notifications
            .CountAsync(n => n.RecipientUserId == recipientUserId && n.Status == NotificationStatus.Unread);
    }

    public async Task<bool> DeleteAsync(int notificationId)
    {
        var notification = await _context.Notifications
            .FirstOrDefaultAsync(n => n.NotificationId == notificationId);

        if (notification == null) return false;

        _context.Notifications.Remove(notification);
        await _context.SaveChangesAsync();
        return true;
    }
}
