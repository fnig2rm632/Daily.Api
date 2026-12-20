using Daily.Application.CQRS.Responses.Events;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.EventTypes.UpdateEventType;

public record UpdateEventTypeCommand(long Id, string Title, string Symbol) : IRequest<Result<EventTypeResponse>>;
