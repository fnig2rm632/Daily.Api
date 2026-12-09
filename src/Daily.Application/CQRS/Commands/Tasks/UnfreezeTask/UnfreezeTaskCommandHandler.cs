using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Tasks.UnfreezeTask;

public class UnfreezeTaskCommandHandler(
    ITaskQueryRepository queryRepository,
    ITaskCommandRepository commandRepository,
    ILogger<UnfreezeTaskCommandHandler> logger)
    : IRequestHandler<UnfreezeTaskCommand, Result>
{
    public async Task<Result> Handle(UnfreezeTaskCommand request, CancellationToken token)
    {
        var task = await queryRepository.GetForUpdate(request.Id, token);

        if (!task.IsSuccess)
        {
            logger.LogWarning("Task {0} not found: unfreeze", request.Id);

            return task.Error;
        }

        var unfrozen = task.Value!.Unfreeze();

        if (!unfrozen.IsSuccess)
        {
            logger.LogWarning("Task {0} unfreeze rejected: {1}", request.Id, unfrozen.Error.Message);

            return unfrozen;
        }

        var updated = await commandRepository.Update(task.Value, token);

        if (!updated.IsSuccess)
            return updated;

        logger.LogInformation("Task {0} unfreeze", request.Id);

        return Result.Success();
    }
}
