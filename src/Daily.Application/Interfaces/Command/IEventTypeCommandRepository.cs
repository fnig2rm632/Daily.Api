using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Command;

public interface IEventTypeCommandRepository
{
    Task<Result<long>> Add(EventType eventType, CancellationToken token);
    Task<Result> Update(EventType eventType, CancellationToken token);
    Task<Result> Delete(long id, CancellationToken token);
}
