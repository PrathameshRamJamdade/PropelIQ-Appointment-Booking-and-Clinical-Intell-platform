using Microsoft.EntityFrameworkCore;
using NotificationService.API.Models;
using NotificationService.API.Enums;

namespace NotificationService.API.Data;

public class NotificationDbContext : DbContext
{
    public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options) { }

    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(n => n.NotificationId);

            entity.Property(n => n.Type)
                  .HasConversion<string>();

            entity.Property(n => n.EntityType)
                  .HasConversion<string>();

            entity.Property(n => n.Status)
                  .HasConversion<string>()
                  .HasDefaultValue(NotificationStatus.Unread);

            entity.Property(n => n.Message)
                  .IsRequired()
                  .HasMaxLength(500);

            entity.Property(n => n.CreatedAt)
                  .HasDefaultValueSql("GETUTCDATE()");
        });
    }
}
