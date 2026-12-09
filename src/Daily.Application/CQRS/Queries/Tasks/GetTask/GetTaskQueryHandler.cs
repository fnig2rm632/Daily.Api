using Daily.Application.CQRS.Responses.Tasks;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Tasks.GetTask;

public class GetTaskQueryHandler(ITaskQueryRepository repository, ILogger<GetTaskQueryHandler> logger)
    : IRequestHandler<GetTaskQuery, Result<TaskResponse>>
{
    public async Task<Result<TaskResponse>> Handle(GetTaskQuery request, CancellationToken token)
    {
        if (request.Id <= 0)
        {
            logger.LogWarning("Task id {0} is invalid", request.Id);

            return Error.Task.TaskNotFound;
        }

        var task = await repository.GetById(request.Id, token);

        if (!task.IsSuccess)
            logger.LogWarning("Task {0} not received: {1}", request.Id, task.Error.Message);
        else
            logger.LogInformation("Task {0} received", request.Id);

        return task;
    }
}
