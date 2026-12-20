using Daily.Application.CQRS.Responses.Events;
using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.EventTypes.UpdateEventType;

public class UpdateEventTypeCommandHandler(
    IEventTypeQueryRepository queryRepository,
    IEventTypeCommandRepository commandRepository,
    ILogger<UpdateEventTypeCommandHandler> logger)
    : IRequestHandler<UpdateEventTypeCommand, Result<EventTypeResponse>>
{
    public async Task<Result<EventTypeResponse>> Handle(UpdateEventTypeCommand request, CancellationToken token)
    {
        var found = await queryRepository.GetForUpdate(request.Id, token);

        if (!found.IsSuccess)
            return found.Error;

        var changed = found.Value!.Change(request.Title, request.Symbol);

        if (!changed.IsSuccess)
            return changed.Error;

        var updated = await commandRepository.Update(found.Value, token);

        if (!updated.IsSuccess)
        {
            logger.LogWarning("Event type {0} not updated: {1}", request.Id, updated.Error.Message);

            return updated.Error;
        }

        return EventTypeResponse.From(found.Value.Id, found.Value.Title, found.Value.Symbol);
    }
}
