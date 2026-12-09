using Daily.Application.CQRS.Queries.Finance.GetSummary;
using Daily.Application.CQRS.Responses.Finance;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/finance")]
[Produces("application/json")]
public class FinanceController(IMediator mediator) : BaseController
{
    [HttpGet("summary")]
    [ProducesResponseType(typeof(SummaryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SummaryResponse>> GetSummaryAsync(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] string groupBy = "category",
        [FromQuery] string kind = "expense",
        CancellationToken token = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var start = from ?? new DateOnly(today.Year, today.Month, 1);
        var end = to ?? start.AddMonths(1).AddDays(-1);

        var response = await mediator.Send(new GetFinanceSummaryQuery(start, end, groupBy, kind), token);

        return HandleResult(response);
    }
}
