using Microsoft.EntityFrameworkCore;
using ReportingService.API.Data;
using ReportingService.API.Enums;
using ReportingService.API.Models;
using ReportingService.API.Repositories.Interfaces;

namespace ReportingService.API.Repositories;

public class ApprovalSummaryRepository : IApprovalSummaryRepository
{
    private readonly ReportingDbContext _context;

    public ApprovalSummaryRepository(ReportingDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ApprovalSummary>> GetAllAsync()
    {
        return await _context.ApprovalSummaries
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<ApprovalSummary?> GetByIdAsync(int approvalSummaryId)
    {
        return await _context.ApprovalSummaries
            .FirstOrDefaultAsync(a => a.ApprovalSummaryId == approvalSummaryId);
    }

    public async Task<ApprovalSummary?> GetByApprovalIdAsync(int approvalId)
    {
        return await _context.ApprovalSummaries
            .FirstOrDefaultAsync(a => a.ApprovalId == approvalId);
    }

    public async Task<IEnumerable<ApprovalSummary>> GetByEntityAsync(string entityType, int entityId)
    {
        return await _context.ApprovalSummaries
            .Where(a => a.EntityType == entityType && a.EntityId == entityId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ApprovalSummary>> GetByStatusAsync(ApprovalStatus status)
    {
        return await _context.ApprovalSummaries
            .Where(a => a.Status == status)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ApprovalSummary>> GetByRequestedByUserIdAsync(int userId)
    {
        return await _context.ApprovalSummaries
            .Where(a => a.RequestedByUserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<int> GetPendingCountAsync()
    {
        return await _context.ApprovalSummaries
            .CountAsync(a => a.Status == ApprovalStatus.Pending);
    }

    public async Task<ApprovalSummary> UpsertAsync(ApprovalSummary approvalSummary)
    {
        var existing = await _context.ApprovalSummaries
            .FirstOrDefaultAsync(a => a.ApprovalId == approvalSummary.ApprovalId);

        if (existing == null)
        {
            approvalSummary.LastSyncedAt = DateTime.UtcNow;
            _context.ApprovalSummaries.Add(approvalSummary);
        }
        else
        {
            existing.EntityType = approvalSummary.EntityType;
            existing.EntityId = approvalSummary.EntityId;
            existing.ApprovalType = approvalSummary.ApprovalType;
            existing.RequestedByUserId = approvalSummary.RequestedByUserId;
            existing.RequestedByUserName = approvalSummary.RequestedByUserName;
            existing.Status = approvalSummary.Status;
            existing.CreatedAt = approvalSummary.CreatedAt;
            existing.LastSyncedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return existing ?? approvalSummary;
    }
}
