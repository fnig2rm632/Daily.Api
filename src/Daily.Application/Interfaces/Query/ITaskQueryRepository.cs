using Daily.Application.CQRS.Queries.Tasks.GetTasks;
using Daily.Application.CQRS.Responses.Common;
using Daily.Application.CQRS.Responses.Tasks;
using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Query;

public interface ITaskQueryRepository
{
    Task<Result<TaskResponse>> GetById(long id, CancellationToken token);
    Task<Result<PagedResponse<TaskResponse>>> GetList(TaskFilter filter, CancellationToken token);
    Task<Result<HomeTask>> GetForUpdate(long id, CancellationToken token);
}
