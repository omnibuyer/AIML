namespace Helpdesk.Core.Enums;

public enum TicketState
{
    NeedsReview,
    Sent,

    /// <summary>Closed by an agent without a reply.</summary>
    Closed
}
