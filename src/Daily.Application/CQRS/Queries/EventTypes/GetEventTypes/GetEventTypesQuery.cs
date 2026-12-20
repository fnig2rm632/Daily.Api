using Daily.Application.CQRS.Responses.Events;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.EventTypes.GetEventTypes;

public record GetEventTypesQuery : IRequest<Result<List<EventTypeResponse>>>;
