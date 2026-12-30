using Helpdesk.Core.Entities;
using Helpdesk.Core.Enums;
using Helpdesk.Core.Exceptions;
using Helpdesk.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Infrastructure.Persistence.Repositories;

public class TicketRepository(AppDbContext db) : ITicketRepository
{
    public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        db.Tickets.Include(t => t.Draft).FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Ticket>> ListAsync(
        TicketState? state = null,
        Category? category = null,
        TicketSort sort = TicketSort.Newest,
        CancellationToken cancellationToken = default)
    {
        var query = db.Tickets.AsNoTracking();

        if (state is not null)
            query = query.Where(t => t.State == state);

        if (category is not null)
            query = query.Where(t => t.Category == category);

        var ordered = sort switch
        {
            TicketSort.Oldest => query.OrderBy(t => t.ReceivedAt),
            TicketSort.RecentlyUpdated => query.OrderByDescending(t => t.UpdatedAt),
            _ => query.OrderByDescending(t => t.ReceivedAt)
        };

        return await ordered.ThenBy(t => t.Id).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Ticket>> ListByThreadAsync(
        string threadId,
        CancellationToken cancellationToken = default) =>
        await db.Tickets
            .AsNoTracking()
            .Where(t => t.ThreadId == threadId)
            .OrderBy(t => t.ReceivedAt)
            .ThenBy(t => t.Id)
            .ToListAsync(cancellationToken);

    public Task<bool> ExistsByMessageIdAsync(string messageId, CancellationToken cancellationToken = default) =>
        db.Tickets.AnyAsync(t => t.MessageId == messageId, cancellationToken);

    public void Add(Ticket ticket) => db.Tickets.Add(ticket);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyConflictException(ex);
        }
    }
}
