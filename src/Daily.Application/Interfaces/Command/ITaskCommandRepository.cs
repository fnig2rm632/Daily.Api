using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Command;

public interface ITaskCommandRepository
{
    Task<Result<long>> Add(HomeTask task, CancellationToken token);
    Task<Result> Update(HomeTask task, CancellationToken token);
    Task<Result> Delete(long id, CancellationToken token);
}
