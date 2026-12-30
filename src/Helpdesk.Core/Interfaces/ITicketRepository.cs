using Helpdesk.Core.Entities;
using Helpdesk.Core.Enums;
using Helpdesk.Core.Exceptions;

namespace Helpdesk.Core.Interfaces;

public interface ITicketRepository
{
    /// <summary>Loads a ticket with its draft, tracked for editing.</summary>
    Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Lists tickets without their drafts. Read-only.</summary>
    Task<IReadOnlyList<Ticket>> ListAsync(
        TicketState? state = null,
        Category? category = null,
        TicketSort sort = TicketSort.Newest,
        CancellationToken cancellationToken = default);

    /// <summary>Lists every ticket in an email thread, oldest first, without drafts. Read-only.</summary>
    Task<IReadOnlyList<Ticket>> ListByThreadAsync(
        string threadId,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByMessageIdAsync(string messageId, CancellationToken cancellationToken = default);

    /// <summary>Stages a new ticket. Call <see cref="SaveChangesAsync"/> to persist it.</summary>
    void Add(Ticket ticket);

    /// <exception cref="ConcurrencyConflictException">Someone else changed the ticket first.</exception>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
