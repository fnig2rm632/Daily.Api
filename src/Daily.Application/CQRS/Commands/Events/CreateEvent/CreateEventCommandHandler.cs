using Daily.Application.CQRS.Responses.Events;
using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;
using EventEntity = Daily.Domain.Entities.Event;

namespace Daily.Application.CQRS.Commands.Events.CreateEvent;

public class CreateEventCommandHandler(
    IEventTypeQueryRepository eventTypeQueryRepository,
    IEventQueryRepository queryRepository,
    IEventCommandRepository commandRepository,
    ILogger<CreateEventCommandHandler> logger)
    : IRequestHandler<CreateEventCommand, Result<EventResponse>>
{
    public async Task<Result<EventResponse>> Handle(CreateEventCommand request, CancellationToken token)
    {
        var eventType = await eventTypeQueryRepository.GetById(request.EventTypeId, token);

        if (!eventType.IsSuccess)
        {
            logger.LogWarning("Event creation rejected: event type {0} not found", request.EventTypeId);

            return eventType.Error;
        }

        var created = EventEntity.Create(
            request.EventTypeId,
            request.UserId,
            request.Title,
            request.StartDate,
            request.RepeatKind,
            request.RepeatInterval,
            request.EndDate,
            request.Note,
            request.Amount,
            request.ExpenseTypeId);

        if (!created.IsSuccess)
        {
            logger.LogWarning("Event creation rejected: {0}", created.Error.Message);

            return created.Error;
        }

        var added = await commandRepository.Add(created.Value!, token);

        if (!added.IsSuccess)
        {
            logger.LogWarning("Event not created: {0}", added.Error.Message);

            return added.Error;
        }

        logger.LogInformation("Event {0} created", added.Value);

        return await queryRepository.GetById(added.Value, token);
    }
}
