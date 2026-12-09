using Daily.Api.Contracts.Schedule;
using Daily.Api.Contracts.Users;
using Daily.Application.CQRS.Commands.User.ChangePassword;
using Daily.Application.CQRS.Commands.User.CreateUser;
using Daily.Application.CQRS.Commands.User.RenameUser;
using Daily.Application.CQRS.Commands.Schedule.AddException;
using Daily.Application.CQRS.Commands.Schedule.DeleteException;
using Daily.Application.CQRS.Commands.Schedule.SetSchedule;
using Daily.Application.CQRS.Queries.Schedule.GetCalendar;
using Daily.Application.CQRS.Queries.Schedule.GetExceptions;
using Daily.Application.CQRS.Queries.Schedule.GetSchedule;
using Daily.Application.CQRS.Responses.Schedule;
using Daily.Application.CQRS.Queries.User.GetUser;
using Daily.Application.CQRS.Queries.User.GetUsers;
using Daily.Application.CQRS.Responses.User;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/users")]
[Produces("application/json")]
public class UsersController(IMediator mediator) : BaseController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<UserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<UserResponse>>> GetUsersAsync(CancellationToken token = default)
    {
        var response = await mediator.Send(new GetUsersQuery(), token);

        return HandleResult(response);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponse>> GetUserAsync(Guid id, CancellationToken token = default)
    {
        var response = await mediator.Send(new GetUserQuery(id), token);

        return HandleResult(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponse>> CreateUserAsync(CreateUserRequest request, CancellationToken token = default)
    {
        var response = await mediator.Send(new CreateUserCommand(request.Login, request.Password), token);

        if (!response.IsSuccess)
            return HandleResult(response);

        return Created($"/api/v1/users/{response.Value!.Id}", response.Value);
    }

    [HttpPatch("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> RenameUserAsync(Guid id, RenameUserRequest request, CancellationToken token = default)
    {
        var response = await mediator.Send(new RenameUserCommand(id, request.Login), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }

    [HttpPost("{id:guid}/password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> ChangePasswordAsync(Guid id, ChangePasswordRequest request, CancellationToken token = default)
    {
        var response = await mediator.Send(new ChangePasswordCommand(id, request.Password), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }

    [HttpGet("{id:guid}/schedule")]
    [ProducesResponseType(typeof(ScheduleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ScheduleResponse>> GetScheduleAsync(Guid id, CancellationToken token = default)
    {
        var response = await mediator.Send(new GetScheduleQuery(id), token);

        return HandleResult(response);
    }

    [HttpPut("{id:guid}/schedule")]
    [ProducesResponseType(typeof(ScheduleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ScheduleResponse>> SetScheduleAsync(Guid id, SetScheduleRequest request, CancellationToken token = default)
    {
        var command = new SetScheduleCommand(id, request.StartDate, request.WeekendDay, request.JobDay);

        var response = await mediator.Send(command, token);

        return HandleResult(response);
    }

    [HttpGet("{id:guid}/calendar")]
    [ProducesResponseType(typeof(List<CalendarDayResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<CalendarDayResponse>>> GetCalendarAsync(
        Guid id,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken token = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var start = from ?? today;
        var end = to ?? start.AddDays(30);

        var response = await mediator.Send(new GetCalendarQuery(id, start, end), token);

        return HandleResult(response);
    }

    [HttpGet("{id:guid}/exceptions")]
    [ProducesResponseType(typeof(List<ScheduleExceptionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<ScheduleExceptionResponse>>> GetExceptionsAsync(
        Guid id,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken token = default)
    {
        var response = await mediator.Send(new GetExceptionsQuery(id, from, to), token);

        return HandleResult(response);
    }

    [HttpPost("{id:guid}/exceptions")]
    [ProducesResponseType(typeof(ScheduleExceptionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ScheduleExceptionResponse>> AddExceptionAsync(
        Guid id,
        AddExceptionRequest request,
        CancellationToken token = default)
    {
        var command = new AddExceptionCommand(id, request.Date, request.Kind, request.Note);

        var response = await mediator.Send(command, token);

        if (!response.IsSuccess)
            return HandleResult(response);

        return Created($"/api/v1/users/{id}/exceptions/{response.Value!.Date}", response.Value);
    }

    [HttpDelete("{id:guid}/exceptions/{date}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteExceptionAsync(Guid id, DateOnly date, CancellationToken token = default)
    {
        var response = await mediator.Send(new DeleteExceptionCommand(id, date), token);

        return response.IsSuccess ? NoContent() : HandleResult(response);
    }
}
