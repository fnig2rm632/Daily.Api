using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.User.RenameUser;

public class RenameUserCommandHandler(
    IUserQueryRepository queryRepository,
    IUserCommandRepository commandRepository,
    ILogger<RenameUserCommandHandler> logger)
    : IRequestHandler<RenameUserCommand, Result>
{
    public async Task<Result> Handle(RenameUserCommand request, CancellationToken token)
    {
        var user = await queryRepository.GetForUpdate(request.Id, token);

        if (!user.IsSuccess)
        {
            logger.LogWarning("User {0} not found for rename", request.Id);

            return user.Error;
        }

        var existing = await queryRepository.GetByLogin(request.Login, token);

        if (existing.IsSuccess && existing.Value!.Id != request.Id)
        {
            logger.LogWarning("User rename rejected: login {0} already exists", request.Login);

            return Error.User.LoginExists;
        }

        var renamed = user.Value!.Rename(request.Login);

        if (!renamed.IsSuccess)
        {
            logger.LogWarning("User {0} rename rejected: {1}", request.Id, renamed.Error.Message);

            return renamed;
        }

        var updated = await commandRepository.Update(user.Value, token);

        if (!updated.IsSuccess)
        {
            logger.LogWarning("User {0} not renamed: {1}", request.Id, updated.Error.Message);

            return updated;
        }

        logger.LogInformation("User {0} renamed to {1}", request.Id, request.Login);

        return Result.Success();
    }
}
