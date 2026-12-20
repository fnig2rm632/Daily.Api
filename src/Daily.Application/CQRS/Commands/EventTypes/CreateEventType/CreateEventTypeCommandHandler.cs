using Daily.Application.CQRS.Responses.Events;
using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;
using EventTypeEntity = Daily.Domain.Entities.EventType;

namespace Daily.Application.CQRS.Commands.EventTypes.CreateEventType;

public class CreateEventTypeCommandHandler(
    IEventTypeCommandRepository commandRepository,
    ILogger<CreateEventTypeCommandHandler> logger)
    : IRequestHandler<CreateEventTypeCommand, Result<EventTypeResponse>>
{
    public async Task<Result<EventTypeResponse>> Handle(CreateEventTypeCommand request, CancellationToken token)
    {
        var eventType = EventTypeEntity.Create(request.Title, request.Symbol);

        if (!eventType.IsSuccess)
        {
            logger.LogWarning("Event type creation rejected: {0}", eventType.Error.Message);

            return eventType.Error;
        }

        var added = await commandRepository.Add(eventType.Value!, token);

        if (!added.IsSuccess)
        {
            logger.LogWarning("Event type {0} not created: {1}", request.Title, added.Error.Message);

            return added.Error;
        }

        logger.LogInformation("Event type {0} created with id {1}", request.Title, added.Value);

        return EventTypeResponse.From(added.Value, eventType.Value!.Title, eventType.Value!.Symbol);
    }
}
