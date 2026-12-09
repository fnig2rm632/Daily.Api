using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Command;

public interface ITaskTypeCommandRepository
{
    Task<Result<long>> Add(TaskType taskType, CancellationToken token);
    Task<Result> Update(TaskType taskType, CancellationToken token);
    Task<Result> Delete(long id, CancellationToken token);
}
