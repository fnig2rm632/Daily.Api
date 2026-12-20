using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Events.DeleteEvent;

public record DeleteEventCommand(long Id) : IRequest<Result>;
