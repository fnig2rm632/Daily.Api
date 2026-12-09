using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Tasks.UpdateTask;

public class UpdateTaskCommandHandler(
    ITaskQueryRepository queryRepository,
    ITaskCommandRepository commandRepository,
    ILogger<UpdateTaskCommandHandler> logger)
    : IRequestHandler<UpdateTaskCommand, Result>
{
    public async Task<Result> Handle(UpdateTaskCommand request, CancellationToken token)
    {
        var task = await queryRepository.GetForUpdate(request.Id, token);

        if (!task.IsSuccess)
        {
            logger.LogWarning("Task {0} not found for update", request.Id);

            return task.Error;
        }

        if (request.TaskTypeId is not null)
        {
            var changed = task.Value!.ChangeTaskType(request.TaskTypeId.Value);

            if (!changed.IsSuccess)
                return changed;
        }

        if (request.DueDate is not null)
        {
            var rescheduled = task.Value!.Reschedule(request.DueDate);

            if (!rescheduled.IsSuccess)
                return rescheduled;
        }

        if (request.Priority is not null)
        {
            var changed = task.Value!.ChangePriority(request.Priority.Value);

            if (!changed.IsSuccess)
                return changed;
        }

        if (request.Complexity is not null)
        {
            var changed = task.Value!.ChangeComplexity(request.Complexity.Value);

            if (!changed.IsSuccess)
                return changed;
        }

        if (request.Description is not null)
        {
            var changed = task.Value!.ChangeDescription(request.Description);

            if (!changed.IsSuccess)
                return changed;
        }

        var updated = await commandRepository.Update(task.Value!, token);

        if (!updated.IsSuccess)
        {
            logger.LogWarning("Task {0} not updated: {1}", request.Id, updated.Error.Message);

            return updated;
        }

        logger.LogInformation("Task {0} updated", request.Id);

        return Result.Success();
    }
}
