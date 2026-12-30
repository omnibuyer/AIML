using Helpdesk.Core.Entities;
using Helpdesk.Core.Enums;

namespace Helpdesk.Api.Dtos;

public static class TicketMapping
{
    public static TicketSummaryDto ToSummaryDto(this Ticket ticket) => new(
        ticket.Id,
        ticket.Subject,
        ticket.SenderEmail,
        ticket.SenderName,
        ticket.Category,
        ticket.Summary,
        ticket.State,
        ticket.SendStatus,
        ticket.NoKbMatch,
        ticket.AiError,
        ticket.ReceivedAt,
        ticket.UpdatedAt);

    /// <param name="thread">Every ticket in the thread. The ticket itself is left out of the result.</param>
    public static TicketDetailDto ToDetailDto(this Ticket ticket, IEnumerable<Ticket> thread)
    {
        var related = thread
            .Where(t => t.Id != ticket.Id)
            .Select(t => new RelatedTicketDto(t.Id, t.Subject, t.Summary, t.State, t.ReceivedAt))
            .ToList();

        return new TicketDetailDto(
            ticket.Id,
            ticket.Version,
            ticket.Subject,
            ticket.Body,
            ticket.SenderEmail,
            ticket.SenderName,
            ticket.ThreadId,
            ticket.Category,
            ticket.Summary,
            ticket.State,
            ticket.SendStatus,
            ticket.NoKbMatch,
            ticket.AiError,
            ticket.ReceivedAt,
            ticket.UpdatedAt,
            ticket.SentAt,
            ticket.ClosedAt,
            ticket.Draft is { } draft ? new DraftDto(draft.Body, draft.IsAiGenerated, draft.UpdatedAt) : null,
            related,
            related.Any(t => t.State == TicketState.NeedsReview));
    }
}
