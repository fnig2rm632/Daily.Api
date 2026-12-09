using Daily.Application.CQRS.Responses.TaskType;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.TaskType.GetTaskType;

public class GetTaskTypeQueryHandler(ITaskTypeQueryRepository repository, ILogger<GetTaskTypeQueryHandler> logger)
    : IRequestHandler<GetTaskTypeQuery, Result<TaskTypeResponse>>
{
    public async Task<Result<TaskTypeResponse>> Handle(GetTaskTypeQuery request, CancellationToken token)
    {
        if (request.Id <= 0)
        {
            logger.LogWarning("Task type id {0} is invalid", request.Id);

            return Error.TaskType.TaskTypeNotFound;
        }

        var taskType = await repository.GetById(request.Id, token);

        if (!taskType.IsSuccess)
            logger.LogWarning("Task type {0} not received: {1}", request.Id, taskType.Error.Message);
        else
            logger.LogInformation("Task type {0} received", request.Id);

        return taskType;
    }
}
