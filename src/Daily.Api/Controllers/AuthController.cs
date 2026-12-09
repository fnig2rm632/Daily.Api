using Daily.Api.Contracts.Auth;
using Daily.Application.CQRS.Queries.Auth.AuthenticateUser;
using Daily.Application.CQRS.Queries.User.GetUser;
using Daily.Application.CQRS.Responses.User;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Daily.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
public class AuthController(IMediator mediator) : BaseController
{
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponse>> LoginAsync(LoginRequest request, CancellationToken token = default)
    {
        var response = await mediator.Send(new AuthenticateUserQuery(request.Login, request.Password), token);

        return HandleResult(response);
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UserResponse>> GetMeAsync(CancellationToken token = default)
    {
        var response = await mediator.Send(new GetUserQuery(CurrentUserId()), token);

        return HandleResult(response);
    }
}
