using Daily.Application.CQRS.Responses.Common;
using Daily.Application.CQRS.Responses.Tasks;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Tasks.GetTasks;

public class GetTasksQueryHandler(ITaskQueryRepository repository, ILogger<GetTasksQueryHandler> logger)
    : IRequestHandler<GetTasksQuery, Result<PagedResponse<TaskResponse>>>
{
    public async Task<Result<PagedResponse<TaskResponse>>> Handle(GetTasksQuery request, CancellationToken token)
    {
        if (request.Filter.Page < 1)
            return Error.Common.InvalidPage;

        if (request.Filter.PageSize is < 1 or > TaskFilter.MaxPageSize)
            return Error.Common.InvalidPageSize(TaskFilter.MaxPageSize);

        var tasks = await repository.GetList(request.Filter, token);

        if (!tasks.IsSuccess)
            logger.LogWarning("Tasks not received: {0}", tasks.Error.Message);
        else
            logger.LogInformation("Tasks received: {0} of {1}", tasks.Value!.Items.Count, tasks.Value.Total);

        return tasks;
    }
}
