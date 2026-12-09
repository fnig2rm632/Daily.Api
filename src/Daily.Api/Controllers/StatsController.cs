using Daily.Application.CQRS.Queries.Stats.GetLoad;
using Daily.Application.CQRS.Queries.Stats.GetTaskBreakdown;
using Daily.Application.CQRS.Responses.Stats;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/stats")]
[Produces("application/json")]
public class StatsController(IMediator mediator) : BaseController
{
    [HttpGet("load")]
    [ProducesResponseType(typeof(List<LoadResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<LoadResponse>>> GetLoadAsync(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken token = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var start = from ?? new DateOnly(today.Year, today.Month, 1);
        var end = to ?? start.AddMonths(1).AddDays(-1);

        var response = await mediator.Send(new GetLoadQuery(start, end), token);

        return HandleResult(response);
    }

    [HttpGet("tasks")]
    [ProducesResponseType(typeof(List<BreakdownResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<BreakdownResponse>>> GetTaskBreakdownAsync(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] string groupBy = "status",
        CancellationToken token = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var start = from ?? new DateOnly(today.Year, today.Month, 1);
        var end = to ?? start.AddMonths(1).AddDays(-1);

        var response = await mediator.Send(new GetTaskBreakdownQuery(start, end, groupBy), token);

        return HandleResult(response);
    }
}
