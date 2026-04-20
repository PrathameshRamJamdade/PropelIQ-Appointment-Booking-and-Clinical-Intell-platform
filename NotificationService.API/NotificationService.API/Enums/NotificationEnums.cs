namespace NotificationService.API.Enums;

public enum NotificationType
{
    ApprovalRequested,
    ApprovalApproved,
    ApprovalRejected,
    AuditAssigned,
    ActionAssigned,
    DueDateReminder
}

public enum NotificationStatus
{
    Unread,
    Read
}

public enum EntityType
{
    Audit,
    Observation,
    Action
}
