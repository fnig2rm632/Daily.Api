using Daily.Application.CQRS.Responses.TaskType;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.TaskType.GetTaskTypes;

public class GetTaskTypesQueryHandler(ITaskTypeQueryRepository repository, ILogger<GetTaskTypesQueryHandler> logger)
    : IRequestHandler<GetTaskTypesQuery, Result<List<TaskTypeResponse>>>
{
    public async Task<Result<List<TaskTypeResponse>>> Handle(GetTaskTypesQuery request, CancellationToken token)
    {
        var taskTypes = await repository.GetAll(token);

        if (!taskTypes.IsSuccess)
            logger.LogWarning("Task types not received: {0}", taskTypes.Error.Message);
        else
            logger.LogInformation("Task types received: {0}", taskTypes.Value!.Count);

        return taskTypes;
    }
}
