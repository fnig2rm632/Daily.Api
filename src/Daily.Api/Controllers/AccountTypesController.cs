using Daily.Api.Contracts.Finance;
using Daily.Application.CQRS.Commands.Finance.CreateAccountType;
using Daily.Application.CQRS.Commands.Finance.DeleteAccountType;
using Daily.Application.CQRS.Commands.Finance.RenameAccountType;
using Daily.Application.CQRS.Queries.Finance.GetAccountTypes;
using Daily.Application.CQRS.Responses.Finance;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/account-types")]
[Produces("application/json")]
public class AccountTypesController(IMediator mediator) : BaseController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<AccountTypeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<AccountTypeResponse>>> GetAccountTypesAsync(CancellationToken token = default)
    {
        var response = await mediator.Send(new GetAccountTypesQuery(), token);

        return HandleResult(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AccountTypeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AccountTypeResponse>> CreateAccountTypeAsync(
        CreateAccountTypeRequest request,
        CancellationToken token = default)
    {
        var response = await mediator.Send(new CreateAccountTypeCommand(request.Title), token);

        if (!response.IsSuccess)
            return HandleResult(response);

        return Created($"/api/v1/account-types/{response.Value!.Id}", response.Value);
    }

    [HttpPatch("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> RenameAccountTypeAsync(long id, RenameAccountTypeRequest request, CancellationToken token = default)
    {
        var response = await mediator.Send(new RenameAccountTypeCommand(id, request.Title), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteAccountTypeAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new DeleteAccountTypeCommand(id), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }
}
