using Helpdesk.Core.Enums;

namespace Helpdesk.Api.Dtos;

/// <summary>A row in the review queue.</summary>
public record TicketSummaryDto(
    Guid Id,
    string Subject,
    string SenderEmail,
    string? SenderName,
    Category? Category,
    string? Summary,
    TicketState State,
    SendStatus SendStatus,
    bool NoKbMatch,
    string? AiError,
    DateTimeOffset ReceivedAt,
    DateTimeOffset UpdatedAt);

public record TicketDetailDto(
    Guid Id,
    int Version,
    string Subject,
    string Body,
    string SenderEmail,
    string? SenderName,
    string ThreadId,
    Category? Category,
    string? Summary,
    TicketState State,
    SendStatus SendStatus,
    bool NoKbMatch,
    string? AiError,
    DateTimeOffset ReceivedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? SentAt,
    DateTimeOffset? ClosedAt,
    DraftDto? Draft,
    IReadOnlyList<RelatedTicketDto> RelatedTickets,
    bool HasOtherOpenTicket);

public record DraftDto(string Body, bool IsAiGenerated, DateTimeOffset UpdatedAt);

/// <summary>Another ticket from the same email thread.</summary>
public record RelatedTicketDto(
    Guid Id,
    string Subject,
    string? Summary,
    TicketState State,
    DateTimeOffset ReceivedAt);

/// <summary>Every change carries the version the agent saw, so stale edits are rejected.</summary>
public record UpdateCategoryRequest
{
    public required Category Category { get; init; }
    public required int Version { get; init; }
}

public record CloseTicketRequest
{
    public required int Version { get; init; }
}
