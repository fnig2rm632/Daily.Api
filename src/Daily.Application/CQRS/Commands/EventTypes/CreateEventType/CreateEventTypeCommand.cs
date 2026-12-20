using Daily.Application.CQRS.Responses.Events;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.EventTypes.CreateEventType;

public record CreateEventTypeCommand(string Title, string Symbol) : IRequest<Result<EventTypeResponse>>;
