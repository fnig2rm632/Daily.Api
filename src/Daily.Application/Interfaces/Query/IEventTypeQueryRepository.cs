using Daily.Application.CQRS.Responses.Events;
using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Query;

public interface IEventTypeQueryRepository
{
    Task<Result<EventTypeResponse>> GetById(long id, CancellationToken token);
    Task<Result<List<EventTypeResponse>>> GetAll(CancellationToken token);
    Task<Result<EventType>> GetForUpdate(long id, CancellationToken token);
}
