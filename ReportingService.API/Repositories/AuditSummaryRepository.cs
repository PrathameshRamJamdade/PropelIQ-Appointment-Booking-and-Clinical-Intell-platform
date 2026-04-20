using Microsoft.EntityFrameworkCore;
using ReportingService.API.Data;
using ReportingService.API.Enums;
using ReportingService.API.Models;
using ReportingService.API.Repositories.Interfaces;

namespace ReportingService.API.Repositories;

public class AuditSummaryRepository : IAuditSummaryRepository
{
    private readonly ReportingDbContext _context;

    public AuditSummaryRepository(ReportingDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AuditSummary>> GetAllAsync()
    {
        return await _context.AuditSummaries
            .OrderByDescending(a => a.LastSyncedAt)
            .ToListAsync();
    }

    public async Task<AuditSummary?> GetByIdAsync(int auditSummaryId)
    {
        return await _context.AuditSummaries
            .FirstOrDefaultAsync(a => a.AuditSummaryId == auditSummaryId);
    }

    public async Task<AuditSummary?> GetByAuditIdAsync(int auditId)
    {
        return await _context.AuditSummaries
            .FirstOrDefaultAsync(a => a.AuditId == auditId);
    }

    public async Task<IEnumerable<AuditSummary>> GetByStatusAsync(AuditStatus status)
    {
        return await _context.AuditSummaries
            .Where(a => a.Status == status)
            .OrderByDescending(a => a.LastSyncedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<AuditSummary>> GetByDepartmentIdAsync(int departmentId)
    {
        return await _context.AuditSummaries
            .Where(a => a.DepartmentId == departmentId)
            .OrderByDescending(a => a.LastSyncedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<AuditSummary>> GetByCreatedByUserIdAsync(int userId)
    {
        return await _context.AuditSummaries
            .Where(a => a.CreatedByUserId == userId)
            .OrderByDescending(a => a.LastSyncedAt)
            .ToListAsync();
    }

    public async Task<AuditSummary> UpsertAsync(AuditSummary auditSummary)
    {
        var existing = await _context.AuditSummaries
            .FirstOrDefaultAsync(a => a.AuditId == auditSummary.AuditId);

        if (existing == null)
        {
            auditSummary.LastSyncedAt = DateTime.UtcNow;
            _context.AuditSummaries.Add(auditSummary);
        }
        else
        {
            existing.AuditCode = auditSummary.AuditCode;
            existing.AuditName = auditSummary.AuditName;
            existing.AuditType = auditSummary.AuditType;
            existing.DepartmentId = auditSummary.DepartmentId;
            existing.DepartmentName = auditSummary.DepartmentName;
            existing.CreatedByUserId = auditSummary.CreatedByUserId;
            existing.CreatedByUserName = auditSummary.CreatedByUserName;
            existing.Status = auditSummary.Status;
            existing.StartDate = auditSummary.StartDate;
            existing.EndDate = auditSummary.EndDate;
            existing.TotalObservations = auditSummary.TotalObservations;
            existing.TotalActions = auditSummary.TotalActions;
            existing.ClosedActions = auditSummary.ClosedActions;
            existing.LastSyncedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return existing ?? auditSummary;
    }
}
