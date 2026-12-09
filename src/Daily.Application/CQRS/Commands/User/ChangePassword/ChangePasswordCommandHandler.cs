using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Application.Interfaces.Security;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.User.ChangePassword;

public class ChangePasswordCommandHandler(
    IUserQueryRepository queryRepository,
    IUserCommandRepository commandRepository,
    IPasswordHasher passwordHasher,
    ILogger<ChangePasswordCommandHandler> logger)
    : IRequestHandler<ChangePasswordCommand, Result>
{
    public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(request.Password))
        {
            logger.LogWarning("Password change rejected: empty password");

            return Error.User.EmptyPassword;
        }

        var user = await queryRepository.GetForUpdate(request.Id, token);

        if (!user.IsSuccess)
        {
            logger.LogWarning("User {0} not found for password change", request.Id);

            return user.Error;
        }

        var changed = user.Value!.ChangePassword(passwordHasher.Hash(request.Password));

        if (!changed.IsSuccess)
        {
            logger.LogWarning("Password change for user {0} rejected: {1}", request.Id, changed.Error.Message);

            return changed;
        }

        var updated = await commandRepository.Update(user.Value, token);

        if (!updated.IsSuccess)
        {
            logger.LogWarning("Password for user {0} not changed: {1}", request.Id, updated.Error.Message);

            return updated;
        }

        logger.LogInformation("Password for user {0} changed", request.Id);

        return Result.Success();
    }
}
