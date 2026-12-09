using Daily.Api.Contracts.Finance;
using Daily.Application.CQRS.Commands.Finance.CreateExpense;
using Daily.Application.CQRS.Commands.Finance.DeleteExpense;
using Daily.Application.CQRS.Queries.Finance.GetExpenses;
using Daily.Application.CQRS.Responses.Finance;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/expenses")]
[Produces("application/json")]
public class ExpensesController(IMediator mediator) : BaseController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<ExpenseResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<ExpenseResponse>>> GetExpensesAsync(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] Guid? userId,
        [FromQuery] long? expenseTypeId,
        CancellationToken token = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var start = from ?? new DateOnly(today.Year, today.Month, 1);
        var end = to ?? start.AddMonths(1).AddDays(-1);

        var filter = new ExpenseFilter(start, end, userId, expenseTypeId);

        var response = await mediator.Send(new GetExpensesQuery(filter), token);

        return HandleResult(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ExpenseResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ExpenseResponse>> CreateExpenseAsync(CreateExpenseRequest request, CancellationToken token = default)
    {
        var command = new CreateExpenseCommand(
            request.Date,
            request.ExpenseTypeId,
            CurrentUserId(),
            request.Cost,
            request.Description);

        var response = await mediator.Send(command, token);

        if (!response.IsSuccess)
            return HandleResult(response);

        return Created($"/api/v1/expenses/{response.Value!.Id}", response.Value);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteExpenseAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new DeleteExpenseCommand(id), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }
}
