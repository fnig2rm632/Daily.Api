using Daily.Api.Contracts.TaskTypes;
using Daily.Application.CQRS.Commands.TaskType.CreateTaskType;
using Daily.Application.CQRS.Commands.TaskType.DeleteTaskType;
using Daily.Application.CQRS.Commands.TaskType.RenameTaskType;
using Daily.Application.CQRS.Queries.TaskType.GetTaskType;
using Daily.Application.CQRS.Queries.TaskType.GetTaskTypes;
using Daily.Application.CQRS.Responses.TaskType;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/task-types")]
[Produces("application/json")]
public class TaskTypesController(IMediator mediator) : BaseController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<TaskTypeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<TaskTypeResponse>>> GetTaskTypesAsync(CancellationToken token = default)
    {
        var response = await mediator.Send(new GetTaskTypesQuery(), token);

        return HandleResult(response);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(TaskTypeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TaskTypeResponse>> GetTaskTypeAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new GetTaskTypeQuery(id), token);

        return HandleResult(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskTypeResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TaskTypeResponse>> CreateTaskTypeAsync(CreateTaskTypeRequest request, CancellationToken token = default)
    {
        var response = await mediator.Send(new CreateTaskTypeCommand(request.Title), token);

        if (!response.IsSuccess)
            return HandleResult(response);

        return Created($"/api/v1/task-types/{response.Value!.Id}", response.Value);
    }

    [HttpPatch("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> RenameTaskTypeAsync(long id, RenameTaskTypeRequest request, CancellationToken token = default)
    {
        var response = await mediator.Send(new RenameTaskTypeCommand(id, request.Title), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteTaskTypeAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new DeleteTaskTypeCommand(id), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }
}
