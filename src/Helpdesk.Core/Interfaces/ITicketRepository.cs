using Helpdesk.Core.Entities;
using Helpdesk.Core.Enums;

namespace Helpdesk.Core.Interfaces;

public interface ITicketRepository
{
    /// <summary>Loads a ticket with its draft, tracked for editing.</summary>
    Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Lists tickets with their drafts, newest first. Read-only.</summary>
    Task<IReadOnlyList<Ticket>> ListAsync(
        TicketState? state = null,
        Category? category = null,
        CancellationToken cancellationToken = default);

    /// <summary>Lists every ticket in an email thread, oldest first. Read-only.</summary>
    Task<IReadOnlyList<Ticket>> ListByThreadAsync(
        string threadId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByMessageIdAsync(string messageId, CancellationToken cancellationToken = default);

    /// <summary>Stages a new ticket. Call <see cref="SaveChangesAsync"/> to persist it.</summary>
    void Add(Ticket ticket);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
