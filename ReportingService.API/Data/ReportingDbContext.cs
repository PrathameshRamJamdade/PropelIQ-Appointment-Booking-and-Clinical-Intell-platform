using Microsoft.EntityFrameworkCore;
using ReportingService.API.Models;

namespace ReportingService.API.Data;

public class ReportingDbContext : DbContext
{
    public ReportingDbContext(DbContextOptions<ReportingDbContext> options) : base(options) { }

    public DbSet<AuditSummary> AuditSummaries => Set<AuditSummary>();
    public DbSet<ObservationSummary> ObservationSummaries => Set<ObservationSummary>();
    public DbSet<ActionSummary> ActionSummaries => Set<ActionSummary>();
    public DbSet<ApprovalSummary> ApprovalSummaries => Set<ApprovalSummary>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditSummary>(entity =>
        {
            entity.HasKey(a => a.AuditSummaryId);
            entity.HasIndex(a => a.AuditId).IsUnique();
            entity.Property(a => a.Status).HasConversion<string>();
            entity.Property(a => a.AuditName).IsRequired().HasMaxLength(200);
            entity.Property(a => a.DepartmentName).IsRequired().HasMaxLength(100);
            entity.Property(a => a.CreatedByUserName).IsRequired().HasMaxLength(100);
            entity.Property(a => a.LastSyncedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<ObservationSummary>(entity =>
        {
            entity.HasKey(o => o.ObservationSummaryId);
            entity.HasIndex(o => o.ObservationId).IsUnique();
            entity.Property(o => o.Severity).HasConversion<string>();
            entity.Property(o => o.Status).HasConversion<string>();
            entity.Property(o => o.Title).IsRequired().HasMaxLength(200);
            entity.Property(o => o.AuditName).IsRequired().HasMaxLength(200);
            entity.Property(o => o.LastSyncedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<ActionSummary>(entity =>
        {
            entity.HasKey(a => a.ActionSummaryId);
            entity.HasIndex(a => a.ActionId).IsUnique();
            entity.Property(a => a.Status).HasConversion<string>();
            entity.Property(a => a.ActionDescription).IsRequired().HasMaxLength(500);
            entity.Property(a => a.AssignedToUserName).IsRequired().HasMaxLength(100);
            entity.Property(a => a.LastSyncedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<ApprovalSummary>(entity =>
        {
            entity.HasKey(a => a.ApprovalSummaryId);
            entity.HasIndex(a => a.ApprovalId).IsUnique();
            entity.Property(a => a.Status).HasConversion<string>();
            entity.Property(a => a.EntityType).IsRequired().HasMaxLength(50);
            entity.Property(a => a.ApprovalType).IsRequired().HasMaxLength(50);
            entity.Property(a => a.RequestedByUserName).IsRequired().HasMaxLength(100);
            entity.Property(a => a.LastSyncedAt).HasDefaultValueSql("GETUTCDATE()");
        });
    }
}
