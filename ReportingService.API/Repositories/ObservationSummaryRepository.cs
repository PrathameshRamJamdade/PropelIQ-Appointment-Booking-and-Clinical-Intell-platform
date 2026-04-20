using Microsoft.EntityFrameworkCore;
using ReportingService.API.Data;
using ReportingService.API.Enums;
using ReportingService.API.Models;
using ReportingService.API.Repositories.Interfaces;

namespace ReportingService.API.Repositories;

public class ObservationSummaryRepository : IObservationSummaryRepository
{
    private readonly ReportingDbContext _context;

    public ObservationSummaryRepository(ReportingDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ObservationSummary>> GetAllAsync()
    {
        return await _context.ObservationSummaries
            .OrderByDescending(o => o.LastSyncedAt)
            .ToListAsync();
    }

    public async Task<ObservationSummary?> GetByIdAsync(int observationSummaryId)
    {
        return await _context.ObservationSummaries
            .FirstOrDefaultAsync(o => o.ObservationSummaryId == observationSummaryId);
    }

    public async Task<ObservationSummary?> GetByObservationIdAsync(int observationId)
    {
        return await _context.ObservationSummaries
            .FirstOrDefaultAsync(o => o.ObservationId == observationId);
    }

    public async Task<IEnumerable<ObservationSummary>> GetByAuditIdAsync(int auditId)
    {
        return await _context.ObservationSummaries
            .Where(o => o.AuditId == auditId)
            .OrderByDescending(o => o.LastSyncedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ObservationSummary>> GetBySeverityAsync(ObservationSeverity severity)
    {
        return await _context.ObservationSummaries
            .Where(o => o.Severity == severity)
            .OrderByDescending(o => o.LastSyncedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ObservationSummary>> GetByStatusAsync(ObservationStatus status)
    {
        return await _context.ObservationSummaries
            .Where(o => o.Status == status)
            .OrderByDescending(o => o.LastSyncedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ObservationSummary>> GetOverdueAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        return await _context.ObservationSummaries
            .Where(o => o.DueDate < today && o.Status != ObservationStatus.Closed)
            .OrderBy(o => o.DueDate)
            .ToListAsync();
    }

    public async Task<ObservationSummary> UpsertAsync(ObservationSummary observationSummary)
    {
        var existing = await _context.ObservationSummaries
            .FirstOrDefaultAsync(o => o.ObservationId == observationSummary.ObservationId);

        if (existing == null)
        {
            observationSummary.LastSyncedAt = DateTime.UtcNow;
            _context.ObservationSummaries.Add(observationSummary);
        }
        else
        {
            existing.AuditId = observationSummary.AuditId;
            existing.AuditName = observationSummary.AuditName;
            existing.Title = observationSummary.Title;
            existing.Severity = observationSummary.Severity;
            existing.Status = observationSummary.Status;
            existing.DueDate = observationSummary.DueDate;
            existing.LastSyncedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return existing ?? observationSummary;
    }
}
