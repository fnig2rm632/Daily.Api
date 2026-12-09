using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Finance.RenameEarningType;

public class RenameEarningTypeCommandHandler(
    IEarningTypeQueryRepository queryRepository,
    IEarningTypeCommandRepository commandRepository,
    ILogger<RenameEarningTypeCommandHandler> logger)
    : IRequestHandler<RenameEarningTypeCommand, Result>
{
    public async Task<Result> Handle(RenameEarningTypeCommand request, CancellationToken token)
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
            logger.LogWarning("Earning type {0} not renamed: {1}", request.Id, updated.Error.Message);

            return updated;
        }

        logger.LogInformation("Earning type {0} renamed to {1}", request.Id, request.Title);

        return Result.Success();
    }
}
