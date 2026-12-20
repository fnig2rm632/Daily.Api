using Daily.Application.CQRS.Responses.Events;
using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Query;

public interface IEventQueryRepository
{
    Task<Result<EventResponse>> GetById(long id, CancellationToken token);
    Task<Result<List<EventResponse>>> GetList(Guid userId, CancellationToken token);
    Task<Result<List<EventOccurrenceResponse>>> GetOccurrences(Guid userId, DateOnly from, DateOnly to, CancellationToken token);
    Task<Result<Event>> GetForUpdate(long id, CancellationToken token);
}
