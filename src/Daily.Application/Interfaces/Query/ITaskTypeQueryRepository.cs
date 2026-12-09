using Daily.Application.CQRS.Responses.TaskType;
using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Query;

public interface ITaskTypeQueryRepository
{
    Task<Result<TaskTypeResponse>> GetById(long id, CancellationToken token);
    Task<Result<List<TaskTypeResponse>>> GetAll(CancellationToken token);
    Task<Result<TaskType>> GetForUpdate(long id, CancellationToken token);
}
