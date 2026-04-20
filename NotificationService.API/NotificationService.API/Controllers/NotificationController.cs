using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotificationService.API.DTOs;
using NotificationService.API.Enums;
using NotificationService.API.Services.Interfaces;

namespace NotificationService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AuthenticatedUser")]
public class NotificationController : ControllerBase
{
    private readonly INotificationService _service;

    public NotificationController(INotificationService service)
    {
        _service = service;
    }

    // POST api/notification
    // Called by other services (ApprovalService, AuditService) to trigger an alert
    [Authorize(Policy = "AuditorOrAbove")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateNotificationDto dto)
    {
        var result = await _service.CreateNotificationAsync(dto);
        return CreatedAtAction(nameof(GetById), new { notificationId = result.NotificationId }, result);
    }

    // POST api/notification/bulk
    // Notify multiple recipients at once (e.g. all auditors assigned to an audit)
    [Authorize(Policy = "AuditorOrAbove")]
    [HttpPost("bulk")]
    public async Task<IActionResult> CreateBulk([FromBody] IEnumerable<CreateNotificationDto> dtos)
    {
        var result = await _service.CreateBulkNotificationsAsync(dtos);
        return Ok(result);
    }

    // GET api/notification/{notificationId}
    [HttpGet("{notificationId:int}")]
    public async Task<IActionResult> GetById(int notificationId)
    {
        var result = await _service.GetByIdAsync(notificationId);
        return result == null ? NotFound() : Ok(result);
    }

    // GET api/notification/user/{recipientUserId}
    // Get full inbox for a user
    [HttpGet("user/{recipientUserId:int}")]
    public async Task<IActionResult> GetByUserId(int recipientUserId)
    {
        var result = await _service.GetByUserIdAsync(recipientUserId);
        return Ok(result);
    }

    // GET api/notification/user/{recipientUserId}/unread
    // Get only unread notifications for a user
    [HttpGet("user/{recipientUserId:int}/unread")]
    public async Task<IActionResult> GetUnreadByUserId(int recipientUserId)
    {
        var result = await _service.GetUnreadByUserIdAsync(recipientUserId);
        return Ok(result);
    }

    // GET api/notification/user/{recipientUserId}/unread-count
    // Get unread count for badge display
    [HttpGet("user/{recipientUserId:int}/unread-count")]
    public async Task<IActionResult> GetUnreadCount(int recipientUserId)
    {
        var count = await _service.GetUnreadCountAsync(recipientUserId);
        return Ok(new { UnreadCount = count });
    }

    // GET api/notification/entity/{entityType}/{entityId}
    // Get all notifications triggered by a specific entity
    [HttpGet("entity/{entityType}/{entityId:int}")]
    public async Task<IActionResult> GetByEntity(EntityType entityType, int entityId)
    {
        var result = await _service.GetByEntityAsync(entityType, entityId);
        return Ok(result);
    }

    // PATCH api/notification/{notificationId}/read
    // Mark a single notification as read
    [HttpPatch("{notificationId:int}/read")]
    public async Task<IActionResult> MarkAsRead(int notificationId)
    {
        var result = await _service.MarkAsReadAsync(notificationId);
        return result == null ? NotFound() : Ok(result);
    }

    // PATCH api/notification/user/{recipientUserId}/read-all
    // Mark all notifications of a user as read
    [HttpPatch("user/{recipientUserId:int}/read-all")]
    public async Task<IActionResult> MarkAllAsRead(int recipientUserId)
    {
        await _service.MarkAllAsReadAsync(recipientUserId);
        return NoContent();
    }

    // DELETE api/notification/{notificationId}
    [Authorize(Policy = "AdminOnly")]
    [HttpDelete("{notificationId:int}")]
    public async Task<IActionResult> Delete(int notificationId)
    {
        var deleted = await _service.DeleteAsync(notificationId);
        return deleted ? NoContent() : NotFound();
    }
}
