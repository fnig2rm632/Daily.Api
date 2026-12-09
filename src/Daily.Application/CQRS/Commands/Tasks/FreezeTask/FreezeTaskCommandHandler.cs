using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Tasks.FreezeTask;

public class FreezeTaskCommandHandler(
    ITaskQueryRepository queryRepository,
    ITaskCommandRepository commandRepository,
    ILogger<FreezeTaskCommandHandler> logger)
    : IRequestHandler<FreezeTaskCommand, Result>
{
    public async Task<Result> Handle(FreezeTaskCommand request, CancellationToken token)
    {
        var task = await queryRepository.GetForUpdate(request.Id, token);

        if (!task.IsSuccess)
        {
            logger.LogWarning("Task {0} not found: freeze", request.Id);

            return task.Error;
        }

        var frozen = task.Value!.Freeze();

        if (!frozen.IsSuccess)
        {
            logger.LogWarning("Task {0} freeze rejected: {1}", request.Id, frozen.Error.Message);

            return frozen;
        }

        var updated = await commandRepository.Update(task.Value, token);

        if (!updated.IsSuccess)
            return updated;

        logger.LogInformation("Task {0} freeze", request.Id);

        return Result.Success();
    }
}
