using Daily.Application.CQRS.Responses.Events;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Events.GetEvents;

public record GetEventsQuery(Guid UserId) : IRequest<Result<List<EventResponse>>>;
