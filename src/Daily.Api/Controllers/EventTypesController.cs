using Daily.Api.Contracts.Events;
using Daily.Application.CQRS.Commands.EventTypes.CreateEventType;
using Daily.Application.CQRS.Commands.EventTypes.DeleteEventType;
using Daily.Application.CQRS.Commands.EventTypes.UpdateEventType;
using Daily.Application.CQRS.Queries.EventTypes.GetEventTypes;
using Daily.Application.CQRS.Responses.Events;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/event-types")]
[Produces("application/json")]
public class EventTypesController(IMediator mediator) : BaseController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<EventTypeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<EventTypeResponse>>> GetEventTypesAsync(CancellationToken token = default)
    {
        var response = await mediator.Send(new GetEventTypesQuery(), token);

        return HandleResult(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(EventTypeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EventTypeResponse>> CreateEventTypeAsync(CreateEventTypeRequest request, CancellationToken token = default)
    {
        var response = await mediator.Send(new CreateEventTypeCommand(request.Title, request.Symbol), token);

        if (!response.IsSuccess)
            return HandleResult(response);

        return Created($"/api/v1/event-types/{response.Value!.Id}", response.Value);
    }

    [HttpPatch("{id:long}")]
    [ProducesResponseType(typeof(EventTypeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EventTypeResponse>> UpdateEventTypeAsync(long id, UpdateEventTypeRequest request, CancellationToken token = default)
    {
        var response = await mediator.Send(new UpdateEventTypeCommand(id, request.Title, request.Symbol), token);

        return HandleResult(response);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteEventTypeAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new DeleteEventTypeCommand(id), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }
}
