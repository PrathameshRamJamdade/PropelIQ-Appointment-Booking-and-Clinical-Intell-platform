using Microsoft.EntityFrameworkCore;
using ReportingService.API.Data;
using ReportingService.API.Enums;
using ReportingService.API.Models;
using ReportingService.API.Repositories.Interfaces;

namespace ReportingService.API.Repositories;

public class ActionSummaryRepository : IActionSummaryRepository
{
    private readonly ReportingDbContext _context;

    public ActionSummaryRepository(ReportingDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ActionSummary>> GetAllAsync()
    {
        return await _context.ActionSummaries
            .OrderByDescending(a => a.LastSyncedAt)
            .ToListAsync();
    }

    public async Task<ActionSummary?> GetByIdAsync(int actionSummaryId)
    {
        return await _context.ActionSummaries
            .FirstOrDefaultAsync(a => a.ActionSummaryId == actionSummaryId);
    }

    public async Task<ActionSummary?> GetByActionIdAsync(int actionId)
    {
        return await _context.ActionSummaries
            .FirstOrDefaultAsync(a => a.ActionId == actionId);
    }

    public async Task<IEnumerable<ActionSummary>> GetByObservationIdAsync(int observationId)
    {
        return await _context.ActionSummaries
            .Where(a => a.ObservationId == observationId)
            .OrderByDescending(a => a.LastSyncedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ActionSummary>> GetByAuditIdAsync(int auditId)
    {
        return await _context.ActionSummaries
            .Where(a => a.AuditId == auditId)
            .OrderByDescending(a => a.LastSyncedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ActionSummary>> GetByAssignedUserIdAsync(int userId)
    {
        return await _context.ActionSummaries
            .Where(a => a.AssignedToUserId == userId)
            .OrderByDescending(a => a.LastSyncedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ActionSummary>> GetByStatusAsync(ActionStatus status)
    {
        return await _context.ActionSummaries
            .Where(a => a.Status == status)
            .OrderByDescending(a => a.LastSyncedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ActionSummary>> GetOverdueAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return await _context.ActionSummaries
            .Where(a => a.DueDate < today && a.Status != ActionStatus.Closed)
            .OrderBy(a => a.DueDate)
            .ToListAsync();
    }

    public async Task<ActionSummary> UpsertAsync(ActionSummary actionSummary)
    {
        var existing = await _context.ActionSummaries
            .FirstOrDefaultAsync(a => a.ActionId == actionSummary.ActionId);

        if (existing == null)
        {
            actionSummary.LastSyncedAt = DateTime.UtcNow;
            _context.ActionSummaries.Add(actionSummary);
        }
        else
        {
            existing.ObservationId = actionSummary.ObservationId;
            existing.AuditId = actionSummary.AuditId;
            existing.ActionDescription = actionSummary.ActionDescription;
            existing.AssignedToUserId = actionSummary.AssignedToUserId;
            existing.AssignedToUserName = actionSummary.AssignedToUserName;
            existing.Status = actionSummary.Status;
            existing.DueDate = actionSummary.DueDate;
            existing.LastSyncedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return existing ?? actionSummary;
    }
}
