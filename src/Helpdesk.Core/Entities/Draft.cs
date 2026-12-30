namespace Helpdesk.Core.Entities;

/// <summary>The reply being prepared for a ticket. Always loaded through its ticket.</summary>
public class Draft
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TicketId { get; set; }

    public required string Body { get; set; }

    /// <summary>The AI's draft before any agent edits. Null when an agent wrote the reply by hand.</summary>
    public string? OriginalAiBody { get; set; }

    /// <summary>False when an agent wrote the reply by hand.</summary>
    public bool IsAiGenerated { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
