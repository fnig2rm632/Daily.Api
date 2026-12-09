using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Tasks.StartTask;

public class StartTaskCommandHandler(
    ITaskQueryRepository queryRepository,
    ITaskCommandRepository commandRepository,
    ILogger<StartTaskCommandHandler> logger)
    : IRequestHandler<StartTaskCommand, Result>
{
    public async Task<Result> Handle(StartTaskCommand request, CancellationToken token)
    {
        var task = await queryRepository.GetForUpdate(request.Id, token);

        if (!task.IsSuccess)
        {
            logger.LogWarning("Task {0} not found: start", request.Id);

            return task.Error;
        }

        var started = task.Value!.Start();

        if (!started.IsSuccess)
        {
            logger.LogWarning("Task {0} start rejected: {1}", request.Id, started.Error.Message);

            return started;
        }

        var updated = await commandRepository.Update(task.Value, token);

        if (!updated.IsSuccess)
            return updated;

        logger.LogInformation("Task {0} start", request.Id);

        return Result.Success();
    }
}
