using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.TaskType.RenameTaskType;

public class RenameTaskTypeCommandHandler(
    ITaskTypeQueryRepository queryRepository,
    ITaskTypeCommandRepository commandRepository,
    ILogger<RenameTaskTypeCommandHandler> logger)
    : IRequestHandler<RenameTaskTypeCommand, Result>
{
    public async Task<Result> Handle(RenameTaskTypeCommand request, CancellationToken token)
    {
        var taskType = await queryRepository.GetForUpdate(request.Id, token);

        if (!taskType.IsSuccess)
        {
            logger.LogWarning("Task type {0} not found for rename", request.Id);

            return taskType.Error;
        }

        var renamed = taskType.Value!.ChangeTitle(request.Title);

        if (!renamed.IsSuccess)
        {
            logger.LogWarning("Task type {0} rename rejected: {1}", request.Id, renamed.Error.Message);

            return renamed;
        }

        var updated = await commandRepository.Update(taskType.Value, token);

        if (!updated.IsSuccess)
        {
            logger.LogWarning("Task type {0} not renamed: {1}", request.Id, updated.Error.Message);

            return updated;
        }

        logger.LogInformation("Task type {0} renamed to {1}", request.Id, request.Title);

        return Result.Success();
    }
}
