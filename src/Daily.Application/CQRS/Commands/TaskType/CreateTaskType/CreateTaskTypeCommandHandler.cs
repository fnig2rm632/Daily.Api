using Daily.Application.CQRS.Responses.TaskType;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using TaskTypeEntity = Daily.Domain.Entities.TaskType;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.TaskType.CreateTaskType;

public class CreateTaskTypeCommandHandler(
    ITaskTypeCommandRepository commandRepository,
    ILogger<CreateTaskTypeCommandHandler> logger)
    : IRequestHandler<CreateTaskTypeCommand, Result<TaskTypeResponse>>
{
    public async Task<Result<TaskTypeResponse>> Handle(CreateTaskTypeCommand request, CancellationToken token)
    {
        var taskType = TaskTypeEntity.Create(request.Title);

        if (!taskType.IsSuccess)
        {
            logger.LogWarning("Task type creation rejected: {0}", taskType.Error.Message);

            return taskType.Error;
        }

        var added = await commandRepository.Add(taskType.Value!, token);

        if (!added.IsSuccess)
        {
            logger.LogWarning("Task type {0} not created: {1}", request.Title, added.Error.Message);

            return added.Error;
        }

        logger.LogInformation("Task type {0} created with id {1}", request.Title, added.Value);

        return TaskTypeResponse.From(added.Value, taskType.Value!.Title);
    }
}
