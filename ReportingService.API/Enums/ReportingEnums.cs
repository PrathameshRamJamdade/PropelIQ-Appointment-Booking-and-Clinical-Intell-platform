namespace ReportingService.API.Enums;

public enum AuditStatus
{
    Draft,
    PendingApproval,
    Scheduled,
    InProgress,
    FindingsSubmitted,
    FindingsApproved,
    Completed
}

public enum ObservationSeverity
{
    Low,
    Medium,
    High,
    Critical
}

public enum ObservationStatus
{
    Draft,
    Submitted,
    Approved,
    Closed
}

public enum ActionStatus
{
    Open,
    InProgress,
    ClosureRequested,
    Closed
}

public enum ApprovalStatus
{
    Pending,
    Approved,
    Rejected
}
