using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Tasks.AssignTask;

public class AssignTaskCommandHandler(
    ITaskQueryRepository queryRepository,
    ITaskCommandRepository commandRepository,
    ILogger<AssignTaskCommandHandler> logger)
    : IRequestHandler<AssignTaskCommand, Result>
{
    public async Task<Result> Handle(AssignTaskCommand request, CancellationToken token)
    {
        var task = await queryRepository.GetForUpdate(request.Id, token);

        if (!task.IsSuccess)
        {
            logger.LogWarning("Task {0} not found for assign", request.Id);

            return task.Error;
        }

        var assigned = task.Value!.Assign(request.PerformerId);

        if (!assigned.IsSuccess)
        {
            logger.LogWarning("Task {0} assign rejected: {1}", request.Id, assigned.Error.Message);

            return assigned;
        }

        var updated = await commandRepository.Update(task.Value, token);

        if (!updated.IsSuccess)
            return updated;

        logger.LogInformation("Task {0} assigned to {1}", request.Id, request.PerformerId);

        return Result.Success();
    }
}
