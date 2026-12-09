using Daily.Api.Contracts.Finance;
using Daily.Application.CQRS.Commands.Finance.DeletePayDay;
using Daily.Application.CQRS.Commands.Finance.SetPayDay;
using Daily.Application.CQRS.Queries.Finance.GetPayDays;
using Daily.Application.CQRS.Responses.Finance;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/pay-days")]
[Produces("application/json")]
public class PayDaysController(IMediator mediator) : BaseController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<PayDayResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<PayDayResponse>>> GetPayDaysAsync(
        [FromQuery] Guid? userId,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken token = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var start = from ?? new DateOnly(today.Year, today.Month, 1);
        var end = to ?? start.AddMonths(1).AddDays(-1);

        var response = await mediator.Send(new GetPayDaysQuery(userId, start, end), token);

        return HandleResult(response);
    }

    [HttpPut("{date}")]
    [ProducesResponseType(typeof(PayDayResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PayDayResponse>> SetPayDayAsync(
        DateOnly date,
        SetPayDayRequest request,
        CancellationToken token = default)
    {
        var response = await mediator.Send(new SetPayDayCommand(CurrentUserId(), date, request.Amount), token);

        return HandleResult(response);
    }

    [HttpDelete("{date}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeletePayDayAsync(DateOnly date, CancellationToken token = default)
    {
        var response = await mediator.Send(new DeletePayDayCommand(CurrentUserId(), date), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }
}
