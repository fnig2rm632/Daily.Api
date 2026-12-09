using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Tasks.CompleteTask;

public class CompleteTaskCommandHandler(
    ITaskQueryRepository queryRepository,
    ITaskCommandRepository commandRepository,
    ILogger<CompleteTaskCommandHandler> logger)
    : IRequestHandler<CompleteTaskCommand, Result>
{
    public async Task<Result> Handle(CompleteTaskCommand request, CancellationToken token)
    {
        var task = await queryRepository.GetForUpdate(request.Id, token);

        if (!task.IsSuccess)
        {
            logger.LogWarning("Task {0} not found for complete", request.Id);

            return task.Error;
        }

        var completed = task.Value!.Complete(request.CompletedBy, DateTime.UtcNow);

        if (!completed.IsSuccess)
        {
            logger.LogWarning("Task {0} complete rejected: {1}", request.Id, completed.Error.Message);

            return completed;
        }

        var updated = await commandRepository.Update(task.Value, token);

        if (!updated.IsSuccess)
            return updated;

        logger.LogInformation("Task {0} completed by {1}", request.Id, request.CompletedBy);

        return Result.Success();
    }
}
