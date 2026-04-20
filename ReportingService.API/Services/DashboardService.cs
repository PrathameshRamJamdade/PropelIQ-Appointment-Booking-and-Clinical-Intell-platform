using ReportingService.API.DTOs;
using ReportingService.API.Enums;
using ReportingService.API.Repositories.Interfaces;
using ReportingService.API.Services.Interfaces;

namespace ReportingService.API.Services;

public class DashboardService : IDashboardService
{
    private readonly IAuditSummaryRepository _auditRepo;
    private readonly IObservationSummaryRepository _observationRepo;
    private readonly IActionSummaryRepository _actionRepo;
    private readonly IApprovalSummaryRepository _approvalRepo;

    public DashboardService(
        IAuditSummaryRepository auditRepo,
        IObservationSummaryRepository observationRepo,
        IActionSummaryRepository actionRepo,
        IApprovalSummaryRepository approvalRepo)
    {
        _auditRepo = auditRepo;
        _observationRepo = observationRepo;
        _actionRepo = actionRepo;
        _approvalRepo = approvalRepo;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        // Run all queries in parallel
        var auditsTask = _auditRepo.GetAllAsync();
        var observationsTask = _observationRepo.GetAllAsync();
        var actionsTask = _actionRepo.GetAllAsync();
        var overdueActionsTask = _actionRepo.GetOverdueAsync();
        var pendingApprovalsTask = _approvalRepo.GetPendingCountAsync();

        await Task.WhenAll(auditsTask, observationsTask, actionsTask, overdueActionsTask, pendingApprovalsTask);

        var audits = (await auditsTask).ToList();
        var observations = (await observationsTask).ToList();
        var actions = (await actionsTask).ToList();
        var overdueActions = (await overdueActionsTask).ToList();

        return new DashboardSummaryDto
        {
            // Audit counts
            TotalAudits = audits.Count,
            AuditsInProgress = audits.Count(a => a.Status == AuditStatus.InProgress),
            AuditsCompleted = audits.Count(a => a.Status == AuditStatus.Completed),
            AuditsPendingApproval = audits.Count(a => a.Status == AuditStatus.PendingApproval),

            // Observation counts
            TotalObservations = observations.Count,
            CriticalObservations = observations.Count(o => o.Severity == ObservationSeverity.Critical),
            HighObservations = observations.Count(o => o.Severity == ObservationSeverity.High),

            // Action counts
            TotalActions = actions.Count,
            OpenActions = actions.Count(a => a.Status == ActionStatus.Open),
            ClosedActions = actions.Count(a => a.Status == ActionStatus.Closed),
            OverdueActions = overdueActions.Count,

            // Approval counts
            PendingApprovals = await pendingApprovalsTask
        };
    }
}
