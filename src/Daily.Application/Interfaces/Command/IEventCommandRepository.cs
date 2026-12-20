using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Command;

public interface IEventCommandRepository
{
    Task<Result<long>> Add(Event eventModel, CancellationToken token);
    Task<Result> Update(Event eventModel, CancellationToken token);
    Task<Result> Delete(long id, CancellationToken token);
    Task<Result> MaterializeDueExpenses(Guid? userId, DateOnly today, CancellationToken token);
}
