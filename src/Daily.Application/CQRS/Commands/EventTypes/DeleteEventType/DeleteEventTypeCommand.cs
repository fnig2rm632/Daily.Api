using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.EventTypes.DeleteEventType;

public record DeleteEventTypeCommand(long Id) : IRequest<Result>;
