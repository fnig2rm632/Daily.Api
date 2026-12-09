using Daily.Application.CQRS.Responses.User;
using Daily.Application.Interfaces.Query;
using Daily.Application.Interfaces.Security;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Auth.AuthenticateUser;

public class AuthenticateUserQueryHandler(
    IUserQueryRepository repository,
    IPasswordHasher passwordHasher,
    ILogger<AuthenticateUserQueryHandler> logger)
    : IRequestHandler<AuthenticateUserQuery, Result<UserResponse>>
{
    public async Task<Result<UserResponse>> Handle(AuthenticateUserQuery request, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(request.Login) || string.IsNullOrWhiteSpace(request.Password))
        {
            logger.LogWarning("Authentication rejected: empty login or password");

            return Error.User.InvalidCredentials;
        }

        var user = await repository.GetForUpdateByLogin(request.Login, token);

        if (!user.IsSuccess)
        {
            logger.LogWarning("Authentication failed for {0}", request.Login);

            return Error.User.InvalidCredentials;
        }

        if (!passwordHasher.Verify(request.Password, user.Value!.Password))
        {
            logger.LogWarning("Authentication failed for {0}", request.Login);

            return Error.User.InvalidCredentials;
        }

        logger.LogInformation("User {0} authenticated", user.Value.Login);

        return UserResponse.From(user.Value);
    }
}
