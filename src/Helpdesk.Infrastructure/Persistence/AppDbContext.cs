using Helpdesk.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        BumpVersions();
        SetTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        BumpVersions();
        SetTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>A ticket's version covers its draft, so a draft-only change bumps it too.</summary>
    private void BumpVersions()
    {
        var changedDraftTicketIds = ChangeTracker.Entries<Draft>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(e => e.Entity.TicketId)
            .ToHashSet();

        foreach (var entry in ChangeTracker.Entries<Ticket>())
        {
            var draftChanged = changedDraftTicketIds.Remove(entry.Entity.Id);

            if (entry.State == EntityState.Modified || (entry.State == EntityState.Unchanged && draftChanged))
            {
                // Based on the loaded value, so retrying a failed save does not skip versions.
                var version = entry.Property(t => t.Version);
                version.CurrentValue = version.OriginalValue + 1;
            }
        }

        if (changedDraftTicketIds.Count > 0)
            throw new InvalidOperationException("Load a draft through its ticket before changing it.");
    }

    private void SetTimestamps()
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var entry in ChangeTracker.Entries().Where(e => e.Entity is Ticket or Draft))
        {
            if (entry.State == EntityState.Added)
                entry.Property(nameof(Ticket.CreatedAt)).CurrentValue = now;

            if (entry.State is EntityState.Added or EntityState.Modified)
                entry.Property(nameof(Ticket.UpdatedAt)).CurrentValue = now;
        }
    }
}
