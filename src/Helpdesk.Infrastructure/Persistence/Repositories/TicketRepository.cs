using Helpdesk.Core.Entities;
using Helpdesk.Core.Enums;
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
        CancellationToken cancellationToken = default)
    {
        var query = db.Tickets.AsNoTracking().Include(t => t.Draft).AsQueryable();

        if (state is not null)
            query = query.Where(t => t.State == state);

        if (category is not null)
            query = query.Where(t => t.Category == category);

        return await query
            .OrderByDescending(t => t.CreatedAt)
            .ThenBy(t => t.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Ticket>> ListByThreadAsync(
        string threadId,
        CancellationToken cancellationToken = default) =>
        await db.Tickets
            .AsNoTracking()
            .Include(t => t.Draft)
            .Where(t => t.ThreadId == threadId)
            .OrderBy(t => t.CreatedAt)
            .ThenBy(t => t.Id)
            .ToListAsync(cancellationToken);

    public Task<bool> ExistsByMessageIdAsync(string messageId, CancellationToken cancellationToken = default) =>
        db.Tickets.AnyAsync(t => t.MessageId == messageId, cancellationToken);

    public void Add(Ticket ticket) => db.Tickets.Add(ticket);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
