using Daily.Api.Contracts.Tasks;
using Daily.Application.CQRS.Commands.Tasks.AssignTask;
using Daily.Application.CQRS.Commands.Tasks.CompleteTask;
using Daily.Application.CQRS.Commands.Tasks.CreateTask;
using Daily.Application.CQRS.Commands.Tasks.DeleteTask;
using Daily.Application.CQRS.Commands.Tasks.FreezeTask;
using Daily.Application.CQRS.Commands.Tasks.StartTask;
using Daily.Application.CQRS.Commands.Tasks.UnfreezeTask;
using Daily.Application.CQRS.Commands.Tasks.UpdateTask;
using Daily.Application.CQRS.Queries.Tasks.GetTask;
using Daily.Application.CQRS.Queries.Tasks.GetTasks;
using Daily.Application.CQRS.Responses.Common;
using Daily.Application.CQRS.Responses.Tasks;
using Daily.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/tasks")]
[Produces("application/json")]
public class TasksController(IMediator mediator) : BaseController
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<TaskResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PagedResponse<TaskResponse>>> GetTasksAsync(
        [FromQuery] Guid? performerId,
        [FromQuery] Guid? creatorId,
        [FromQuery] string[]? status,
        [FromQuery] long[]? taskTypeId,
        [FromQuery] DateOnly? dueFrom,
        [FromQuery] DateOnly? dueTo,
        [FromQuery] bool? overdue,
        [FromQuery] short[]? priority,
        [FromQuery] short[]? complexity,
        [FromQuery] string? search,
        [FromQuery] string? sort,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = TaskFilter.DefaultPageSize,
        CancellationToken token = default)
    {
        var statuses = new List<StatusType>();

        if (status is not null)
        {
            foreach (var value in status)
            {
                var parsed = ParseStatus(value);

                if (parsed is null)
                    return BadRequest($"Unknown status: {value}");

                statuses.Add(parsed.Value);
            }
        }

        if (dueFrom is not null && dueTo is not null && dueFrom > dueTo)
            return BadRequest("Due from cannot be greater than due to");

        var filter = new TaskFilter(
            performerId,
            creatorId,
            statuses.Count > 0 ? statuses.ToArray() : null,
            taskTypeId,
            dueFrom,
            dueTo,
            overdue,
            priority,
            complexity,
            search,
            sort,
            page,
            pageSize);

        var response = await mediator.Send(new GetTasksQuery(filter), token);

        return HandleResult(response);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TaskResponse>> GetTaskAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new GetTaskQuery(id), token);

        return HandleResult(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TaskResponse>> CreateTaskAsync(CreateTaskRequest request, CancellationToken token = default)
    {
        var command = new CreateTaskCommand(
            request.TaskTypeId,
            request.PerformerId,
            CurrentUserId(),
            request.Priority,
            request.Complexity,
            request.DueDate,
            request.Description);

        var response = await mediator.Send(command, token);

        if (!response.IsSuccess)
            return HandleResult(response);

        return Created($"/api/v1/tasks/{response.Value!.Id}", response.Value);
    }

    [HttpPatch("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> UpdateTaskAsync(long id, UpdateTaskRequest request, CancellationToken token = default)
    {
        var command = new UpdateTaskCommand(
            id,
            request.TaskTypeId,
            request.DueDate,
            request.Priority,
            request.Complexity,
            request.Description);

        var response = await mediator.Send(command, token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteTaskAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new DeleteTaskCommand(id), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }

    [HttpPost("{id:long}/assign")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> AssignTaskAsync(long id, AssignTaskRequest request, CancellationToken token = default)
    {
        var response = await mediator.Send(new AssignTaskCommand(id, request.PerformerId), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }

    [HttpPost("{id:long}/start")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> StartTaskAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new StartTaskCommand(id), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }

    [HttpPost("{id:long}/complete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> CompleteTaskAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new CompleteTaskCommand(id, CurrentUserId()), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }

    [HttpPost("{id:long}/freeze")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> FreezeTaskAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new FreezeTaskCommand(id), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }

    [HttpPost("{id:long}/unfreeze")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> UnfreezeTaskAsync(long id, CancellationToken token = default)
    {
        var response = await mediator.Send(new UnfreezeTaskCommand(id), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }

    private static StatusType? ParseStatus(string value) => value.ToLowerInvariant() switch
    {
        "new" => StatusType.New,
        "in-progress" => StatusType.InProgress,
        "complete" => StatusType.Complete,
        "frozen" => StatusType.Frozen,
        _ => null
    };
}
