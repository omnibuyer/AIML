using Helpdesk.Core.Enums;

namespace Helpdesk.Core.Entities;

/// <summary>One inbound support email. A follow-up is a new ticket with the same thread ID.</summary>
public class Ticket
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public required string Subject { get; set; }
    public required string Body { get; set; }
    public required string SenderEmail { get; set; }
    public string? SenderName { get; set; }

    /// <summary>Gmail thread ID, shared by every ticket in the conversation.</summary>
    public required string ThreadId { get; set; }

    /// <summary>Gmail message ID. Unique, so an email is never ingested twice.</summary>
    public required string MessageId { get; set; }

    /// <summary>Null until the ticket has been classified.</summary>
    public Category? Category { get; set; }

    /// <summary>Null until the ticket has been summarized.</summary>
    public string? Summary { get; set; }

    public TicketState State { get; set; } = TicketState.NeedsReview;

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? SentAt { get; set; }

    public Draft? Draft { get; set; }
}
