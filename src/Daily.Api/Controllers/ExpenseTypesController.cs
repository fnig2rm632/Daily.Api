using Daily.Api.Contracts.Finance;
using Daily.Application.CQRS.Commands.Finance.CreateExpenseType;
using Daily.Application.CQRS.Commands.Finance.DeleteExpenseType;
using Daily.Application.CQRS.Commands.Finance.RenameExpenseType;
using Daily.Application.CQRS.Queries.Finance.GetExpenseType;
using Daily.Application.CQRS.Queries.Finance.GetExpenseTypes;
using Daily.Application.CQRS.Responses.Finance;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/expense-types")]
[Produces("application/json")]
public class ExpenseTypesController(IMediator mediator) : BaseController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<ExpenseTypeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<ExpenseTypeResponse>>> GetExpenseTypesAsync(CancellationToken token = default)
    {
        var response = await mediator.Send(new GetExpenseTypesQuery(), token);

        return HandleResult(response);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ExpenseTypeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ExpenseTypeResponse>> GetExpenseTypeAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new GetExpenseTypeQuery(id), token);

        return HandleResult(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ExpenseTypeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ExpenseTypeResponse>> CreateExpenseTypeAsync(
        CreateExpenseTypeRequest request,
        CancellationToken token = default)
    {
        var response = await mediator.Send(new CreateExpenseTypeCommand(request.Title), token);

        if (!response.IsSuccess)
            return HandleResult(response);

        return Created($"/api/v1/expense-types/{response.Value!.Id}", response.Value);
    }

    [HttpPatch("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> RenameExpenseTypeAsync(long id, RenameExpenseTypeRequest request, CancellationToken token = default)
    {
        var response = await mediator.Send(new RenameExpenseTypeCommand(id, request.Title), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteExpenseTypeAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new DeleteExpenseTypeCommand(id), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }
}
