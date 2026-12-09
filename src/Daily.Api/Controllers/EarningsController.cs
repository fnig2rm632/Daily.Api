using Daily.Api.Contracts.Finance;
using Daily.Application.CQRS.Commands.Finance.CreateEarning;
using Daily.Application.CQRS.Commands.Finance.DeleteEarning;
using Daily.Application.CQRS.Queries.Finance.GetEarnings;
using Daily.Application.CQRS.Responses.Finance;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/earnings")]
[Produces("application/json")]
public class EarningsController(IMediator mediator) : BaseController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<EarningResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<EarningResponse>>> GetEarningsAsync(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] Guid? userId,
        [FromQuery] long? earningTypeId,
        CancellationToken token = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var start = from ?? new DateOnly(today.Year, today.Month, 1);
        var end = to ?? start.AddMonths(1).AddDays(-1);

        var filter = new EarningFilter(start, end, userId, earningTypeId);

        var response = await mediator.Send(new GetEarningsQuery(filter), token);

        return HandleResult(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(EarningResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EarningResponse>> CreateEarningAsync(
        CreateEarningRequest request,
        CancellationToken token = default)
    {
        var command = new CreateEarningCommand(
            request.Date,
            request.EarningTypeId,
            CurrentUserId(),
            request.AccountInId,
            request.AccountOutId,
            request.Cost,
            request.Description);

        var response = await mediator.Send(command, token);

        if (!response.IsSuccess)
            return HandleResult(response);

        return Created($"/api/v1/earnings/{response.Value!.Id}", response.Value);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteEarningAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new DeleteEarningCommand(id), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }
}
