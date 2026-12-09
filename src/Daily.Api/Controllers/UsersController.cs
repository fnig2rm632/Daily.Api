using Daily.Api.Contracts.Users;
using Daily.Application.CQRS.Commands.User.ChangePassword;
using Daily.Application.CQRS.Commands.User.CreateUser;
using Daily.Application.CQRS.Commands.User.RenameUser;
using Daily.Application.CQRS.Queries.User.GetUser;
using Daily.Application.CQRS.Queries.User.GetUsers;
using Daily.Application.CQRS.Responses.User;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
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
}
