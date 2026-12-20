using Daily.Api.Contracts.Events;
using Daily.Application.CQRS.Commands.Events.CreateEvent;
using Daily.Application.CQRS.Commands.Events.DeleteEvent;
using Daily.Application.CQRS.Commands.Events.UpdateEvent;
using Daily.Application.CQRS.Queries.Events.GetEventOccurrences;
using Daily.Application.CQRS.Queries.Events.GetEvents;
using Daily.Application.CQRS.Responses.Events;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/events")]
[Produces("application/json")]
public class EventsController(IMediator mediator) : BaseController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<EventResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<EventResponse>>> GetEventsAsync(CancellationToken token = default)
    {
        var response = await mediator.Send(new GetEventsQuery(CurrentUserId()), token);

        return HandleResult(response);
    }

    [HttpGet("occurrences")]
    [ProducesResponseType(typeof(List<EventOccurrenceResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<EventOccurrenceResponse>>> GetOccurrencesAsync(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken token = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var start = from ?? new DateOnly(today.Year, today.Month, 1);
        var end = to ?? start.AddMonths(1).AddDays(-1);

        var response = await mediator.Send(new GetEventOccurrencesQuery(CurrentUserId(), start, end), token);

        return HandleResult(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(EventResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EventResponse>> CreateEventAsync(CreateEventRequest request, CancellationToken token = default)
    {
        var command = new CreateEventCommand(
            CurrentUserId(),
            request.EventTypeId,
            request.Title,
            request.StartDate,
            request.RepeatKind,
            request.RepeatInterval,
            request.EndDate,
            request.Note,
            request.Amount,
            request.ExpenseTypeId);

        var response = await mediator.Send(command, token);

        if (!response.IsSuccess)
            return HandleResult(response);

        return Created($"/api/v1/events/{response.Value!.Id}", response.Value);
    }

    [HttpPatch("{id:long}")]
    [ProducesResponseType(typeof(EventResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EventResponse>> UpdateEventAsync(long id, UpdateEventRequest request, CancellationToken token = default)
    {
        var command = new UpdateEventCommand(
            id,
            request.EventTypeId,
            request.Title,
            request.StartDate,
            request.RepeatKind,
            request.RepeatInterval,
            request.EndDate,
            request.Note,
            request.Amount,
            request.ExpenseTypeId);

        var response = await mediator.Send(command, token);

        return HandleResult(response);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteEventAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new DeleteEventCommand(id), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }
}
