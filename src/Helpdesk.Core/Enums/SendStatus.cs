namespace Helpdesk.Core.Enums;

/// <summary>Progress of sending a ticket's reply. Separate from <see cref="TicketState"/>.</summary>
public enum SendStatus
{
    NotSent,

    /// <summary>Saved before calling Gmail, so a crash mid-send is not mistaken for "not sent".</summary>
    Sending,

    /// <summary>Definitely not sent. Safe to retry.</summary>
    Failed,

    /// <summary>May have been sent. An agent must check the thread before retrying.</summary>
    Unknown,

    Sent
}
