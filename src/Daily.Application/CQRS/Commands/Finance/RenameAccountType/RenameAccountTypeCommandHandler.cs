using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Finance.RenameAccountType;

public class RenameAccountTypeCommandHandler(
    IAccountTypeQueryRepository queryRepository,
    IAccountTypeCommandRepository commandRepository,
    ILogger<RenameAccountTypeCommandHandler> logger)
    : IRequestHandler<RenameAccountTypeCommand, Result>
{
    public async Task<Result> Handle(RenameAccountTypeCommand request, CancellationToken token)
    {
        var type = await queryRepository.GetForUpdate(request.Id, token);

        if (!type.IsSuccess)
            return type.Error;

        var renamed = type.Value!.ChangeTitle(request.Title);

        if (!renamed.IsSuccess)
            return renamed;

        var updated = await commandRepository.Update(type.Value, token);

        if (!updated.IsSuccess)
        {
            logger.LogWarning("Account type {0} not renamed: {1}", request.Id, updated.Error.Message);

            return updated;
        }

        logger.LogInformation("Account type {0} renamed to {1}", request.Id, request.Title);

        return Result.Success();
    }
}
