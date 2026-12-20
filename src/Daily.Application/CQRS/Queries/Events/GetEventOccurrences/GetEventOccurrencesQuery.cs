using Daily.Application.CQRS.Responses.Events;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Events.GetEventOccurrences;

public record GetEventOccurrencesQuery(Guid UserId, DateOnly From, DateOnly To)
    : IRequest<Result<List<EventOccurrenceResponse>>>;
