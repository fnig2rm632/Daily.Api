using Daily.Application.CQRS.Responses.Tasks;
using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Tasks.CreateTask;

public class CreateTaskCommandHandler(
    ITaskTypeQueryRepository taskTypeQueryRepository,
    ITaskQueryRepository queryRepository,
    ITaskCommandRepository commandRepository,
    ILogger<CreateTaskCommandHandler> logger)
    : IRequestHandler<CreateTaskCommand, Result<TaskResponse>>
{
    public async Task<Result<TaskResponse>> Handle(CreateTaskCommand request, CancellationToken token)
    {
        var taskType = await taskTypeQueryRepository.GetById(request.TaskTypeId, token);

        if (!taskType.IsSuccess)
        {
            logger.LogWarning("Task creation rejected: task type {0} not found", request.TaskTypeId);

            return taskType.Error;
        }

        var task = HomeTask.Create(
            request.TaskTypeId,
            request.PerformerId,
            request.CreatorId,
            request.Priority,
            request.Complexity,
            request.DueDate,
            request.Description);

        if (!task.IsSuccess)
        {
            logger.LogWarning("Task creation rejected: {0}", task.Error.Message);

            return task.Error;
        }

        var added = await commandRepository.Add(task.Value!, token);

        if (!added.IsSuccess)
        {
            logger.LogWarning("Task not created: {0}", added.Error.Message);

            return added.Error;
        }

        logger.LogInformation("Task {0} created", added.Value);

        var created = await queryRepository.GetById(added.Value, token);

        return created;
    }
}
