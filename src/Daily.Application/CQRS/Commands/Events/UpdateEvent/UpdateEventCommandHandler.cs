using Daily.Application.CQRS.Responses.Events;
using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Events.UpdateEvent;

public class UpdateEventCommandHandler(
    IEventQueryRepository queryRepository,
    IEventCommandRepository commandRepository,
    ILogger<UpdateEventCommandHandler> logger)
    : IRequestHandler<UpdateEventCommand, Result<EventResponse>>
{
    public async Task<Result<EventResponse>> Handle(UpdateEventCommand request, CancellationToken token)
    {
        var found = await queryRepository.GetForUpdate(request.Id, token);

        if (!found.IsSuccess)
            return found.Error;

        var changed = found.Value!.Change(
            request.EventTypeId,
            request.Title,
            request.StartDate,
            request.RepeatKind,
            request.RepeatInterval,
            request.EndDate,
            request.Note,
            request.Amount,
            request.ExpenseTypeId);

        if (!changed.IsSuccess)
        {
            logger.LogWarning("Event update rejected: {0}", changed.Error.Message);

            return changed.Error;
        }

        var updated = await commandRepository.Update(found.Value, token);

        if (!updated.IsSuccess)
        {
            logger.LogWarning("Event {0} not updated: {1}", request.Id, updated.Error.Message);

            return updated.Error;
        }

        logger.LogInformation("Event {0} updated", request.Id);

        return await queryRepository.GetById(request.Id, token);
    }
}
