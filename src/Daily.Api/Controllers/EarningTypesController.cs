using Daily.Api.Contracts.Finance;
using Daily.Application.CQRS.Commands.Finance.CreateEarningType;
using Daily.Application.CQRS.Commands.Finance.DeleteEarningType;
using Daily.Application.CQRS.Commands.Finance.RenameEarningType;
using Daily.Application.CQRS.Queries.Finance.GetEarningType;
using Daily.Application.CQRS.Queries.Finance.GetEarningTypes;
using Daily.Application.CQRS.Responses.Finance;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/earning-types")]
[Produces("application/json")]
public class EarningTypesController(IMediator mediator) : BaseController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<EarningTypeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<EarningTypeResponse>>> GetEarningTypesAsync(CancellationToken token = default)
    {
        var response = await mediator.Send(new GetEarningTypesQuery(), token);

        return HandleResult(response);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(EarningTypeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EarningTypeResponse>> GetEarningTypeAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new GetEarningTypeQuery(id), token);

        return HandleResult(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(EarningTypeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<EarningTypeResponse>> CreateEarningTypeAsync(
        CreateEarningTypeRequest request,
        CancellationToken token = default)
    {
        var response = await mediator.Send(new CreateEarningTypeCommand(request.Title), token);

        if (!response.IsSuccess)
            return HandleResult(response);

        return Created($"/api/v1/earning-types/{response.Value!.Id}", response.Value);
    }

    [HttpPatch("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> RenameEarningTypeAsync(long id, RenameEarningTypeRequest request, CancellationToken token = default)
    {
        var response = await mediator.Send(new RenameEarningTypeCommand(id, request.Title), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteEarningTypeAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new DeleteEarningTypeCommand(id), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }
}
