using Helpdesk.Api.Dtos;
using Helpdesk.Core.Entities;
using Helpdesk.Core.Enums;
using Helpdesk.Core.Exceptions;
using Helpdesk.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController(ITicketRepository tickets) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TicketSummaryDto>>> List(
        [FromQuery] TicketState? state,
        [FromQuery] Category? category,
        [FromQuery] TicketSort sort = TicketSort.Newest,
        CancellationToken cancellationToken = default)
    {
        var results = await tickets.ListAsync(state, category, sort, cancellationToken);
        return results.Select(t => t.ToSummaryDto()).ToList();
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<TicketDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketDetailDto>> Get(Guid id, CancellationToken cancellationToken)
    {
        var ticket = await tickets.GetByIdAsync(id, cancellationToken);
        return ticket is null ? NotFound() : await ToDetailAsync(ticket, cancellationToken);
    }

    /// <summary>Corrects the AI's category.</summary>
    [HttpPut("{id:guid}/category")]
    [ProducesResponseType<TicketDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketDetailDto>> UpdateCategory(
        Guid id,
        UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var ticket = await tickets.GetByIdAsync(id, cancellationToken);
        if (ticket is null)
            return NotFound();
        if (ticket.Version != request.Version)
            return StaleVersion();

        ticket.Category = request.Category;

        return await SaveAsync(ticket, cancellationToken);
    }

    /// <summary>Closes a ticket that needs no reply, such as spam or a duplicate.</summary>
    [HttpPost("{id:guid}/close")]
    [ProducesResponseType<TicketDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketDetailDto>> Close(
        Guid id,
        CloseTicketRequest request,
        CancellationToken cancellationToken)
    {
        var ticket = await tickets.GetByIdAsync(id, cancellationToken);
        if (ticket is null)
            return NotFound();
        if (ticket.Version != request.Version)
            return StaleVersion();
        if (ticket.State != TicketState.NeedsReview)
            return Problem(
                title: "Only a ticket that needs review can be closed.",
                statusCode: StatusCodes.Status409Conflict);

        ticket.State = TicketState.Closed;
        ticket.ClosedAt = DateTimeOffset.UtcNow;

        return await SaveAsync(ticket, cancellationToken);
    }

    private async Task<ActionResult<TicketDetailDto>> SaveAsync(Ticket ticket, CancellationToken cancellationToken)
    {
        try
        {
            await tickets.SaveChangesAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException)
        {
            return StaleVersion();
        }

        return await ToDetailAsync(ticket, cancellationToken);
    }

    private async Task<TicketDetailDto> ToDetailAsync(Ticket ticket, CancellationToken cancellationToken) =>
        ticket.ToDetailDto(await tickets.ListByThreadAsync(ticket.ThreadId, cancellationToken));

    private ObjectResult StaleVersion() => Problem(
        title: "This ticket was changed by someone else.",
        detail: "Reload the ticket and try again.",
        statusCode: StatusCodes.Status409Conflict);
}
