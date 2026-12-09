using Daily.Application.CQRS.Responses.User;
using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Application.Interfaces.Security;
using Daily.Domain.Common;
using UserEntity = Daily.Domain.Entities.User;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.User.CreateUser;

public class CreateUserCommandHandler(
    IUserQueryRepository queryRepository,
    IUserCommandRepository commandRepository,
    IPasswordHasher passwordHasher,
    ILogger<CreateUserCommandHandler> logger)
    : IRequestHandler<CreateUserCommand, Result<UserResponse>>
{
    public async Task<Result<UserResponse>> Handle(CreateUserCommand request, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(request.Password))
        {
            logger.LogWarning("User creation rejected: empty password for {0}", request.Login);

            return Error.User.EmptyPassword;
        }

        var existing = await queryRepository.GetByLogin(request.Login, token);

        if (existing.IsSuccess)
        {
            logger.LogWarning("User creation rejected: login {0} already exists", request.Login);

            return Error.User.LoginExists;
        }

        var user = UserEntity.Create(request.Login, passwordHasher.Hash(request.Password));

        if (!user.IsSuccess)
        {
            logger.LogWarning("User creation rejected: {0}", user.Error.Message);

            return user.Error;
        }

        var added = await commandRepository.Add(user.Value!, token);

        if (!added.IsSuccess)
        {
            logger.LogWarning("User {0} not created: {1}", request.Login, added.Error.Message);

            return added.Error;
        }

        logger.LogInformation("User {0} created with id {1}", request.Login, user.Value!.Id);

        return UserResponse.From(user.Value!);
    }
}
