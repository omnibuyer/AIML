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

    /// <summary>True when no knowledge base article matched, so the draft is only a holding reply.</summary>
    public bool NoKbMatch { get; set; }

    /// <summary>The last AI processing error, or null if it succeeded or has not run.</summary>
    public string? AiError { get; set; }

    public TicketState State { get; set; } = TicketState.NeedsReview;
    public SendStatus SendStatus { get; set; } = SendStatus.NotSent;

    /// <summary>Increases on every save that changes the ticket or its draft. Set by the DbContext.</summary>
    public int Version { get; set; }

    /// <summary>When the email reached the mailbox, which can be earlier than ingestion.</summary>
    public required DateTimeOffset ReceivedAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? SentAt { get; set; }
    public Guid? SentByUserId { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }
    public Guid? ClosedByUserId { get; set; }

    public Draft? Draft { get; set; }
}
