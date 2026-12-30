using Helpdesk.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Helpdesk.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("tickets");

        // IDs are generated in code, so EF must not treat a set key as an existing row.
        builder.Property(t => t.Id).ValueGeneratedNever();

        // Email headers have no reliable length limit, so inbound text is left unbounded.
        builder.Property(t => t.ThreadId).HasMaxLength(255);
        builder.Property(t => t.MessageId).HasMaxLength(255);
        builder.Property(t => t.Category).HasConversion<string>().HasMaxLength(50);
        builder.Property(t => t.State).HasConversion<string>().HasMaxLength(50);
        builder.Property(t => t.SendStatus).HasConversion<string>().HasMaxLength(50);
        builder.Property(t => t.Version).IsConcurrencyToken();

        builder.HasIndex(t => t.MessageId).IsUnique();
        builder.HasIndex(t => t.ThreadId);
        builder.HasIndex(t => new { t.State, t.ReceivedAt });

        builder.HasOne(t => t.Draft)
            .WithOne()
            .HasForeignKey<Draft>(d => d.TicketId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
