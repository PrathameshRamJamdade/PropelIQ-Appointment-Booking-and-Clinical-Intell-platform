using NotificationService.API.DTOs;
using NotificationService.API.Enums;
using NotificationService.API.Models;
using NotificationService.API.Repositories.Interfaces;
using NotificationService.API.Services.Interfaces;

namespace NotificationService.API.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _repository;

    public NotificationService(INotificationRepository repository)
    {
        _repository = repository;
    }

    public async Task<NotificationResponseDto> CreateNotificationAsync(CreateNotificationDto dto)
    {
        var notification = MapToModel(dto);
        var created = await _repository.CreateAsync(notification);
        return MapToDto(created);
    }

    public async Task<IEnumerable<NotificationResponseDto>> CreateBulkNotificationsAsync(IEnumerable<CreateNotificationDto> dtos)
    {
        var results = new List<NotificationResponseDto>();
        foreach (var dto in dtos)
        {
            var notification = MapToModel(dto);
            var created = await _repository.CreateAsync(notification);
            results.Add(MapToDto(created));
        }
        return results;
    }

    public async Task<NotificationResponseDto?> GetByIdAsync(int notificationId)
    {
        var notification = await _repository.GetByIdAsync(notificationId);
        return notification == null ? null : MapToDto(notification);
    }

    public async Task<IEnumerable<NotificationResponseDto>> GetByUserIdAsync(int recipientUserId)
    {
        var notifications = await _repository.GetByUserIdAsync(recipientUserId);
        return notifications.Select(MapToDto);
    }

    public async Task<IEnumerable<NotificationResponseDto>> GetUnreadByUserIdAsync(int recipientUserId)
    {
        var notifications = await _repository.GetUnreadByUserIdAsync(recipientUserId);
        return notifications.Select(MapToDto);
    }

    public async Task<IEnumerable<NotificationResponseDto>> GetByEntityAsync(EntityType entityType, int entityId)
    {
        var notifications = await _repository.GetByEntityAsync(entityType, entityId);
        return notifications.Select(MapToDto);
    }

    public async Task<NotificationResponseDto?> MarkAsReadAsync(int notificationId)
    {
        var notification = await _repository.MarkAsReadAsync(notificationId);
        return notification == null ? null : MapToDto(notification);
    }

    public async Task MarkAllAsReadAsync(int recipientUserId)
    {
        await _repository.MarkAllAsReadAsync(recipientUserId);
    }

    public async Task<int> GetUnreadCountAsync(int recipientUserId)
    {
        return await _repository.GetUnreadCountAsync(recipientUserId);
    }

    public async Task<bool> DeleteAsync(int notificationId)
    {
        return await _repository.DeleteAsync(notificationId);
    }

    // ── Mappers ──────────────────────────────────────────────────────────────

    private static Notification MapToModel(CreateNotificationDto dto) => new()
    {
        RecipientUserId = dto.RecipientUserId,
        Type = dto.Type,
        EntityType = dto.EntityType,
        EntityId = dto.EntityId,
        Message = dto.Message,
        Status = NotificationStatus.Unread,
        CreatedAt = DateTime.UtcNow
    };

    private static NotificationResponseDto MapToDto(Notification n) => new()
    {
        NotificationId = n.NotificationId,
        RecipientUserId = n.RecipientUserId,
        Type = n.Type.ToString(),
        EntityType = n.EntityType.ToString(),
        EntityId = n.EntityId,
        Message = n.Message,
        Status = n.Status.ToString(),
        CreatedAt = n.CreatedAt,
        ReadAt = n.ReadAt
    };
}
