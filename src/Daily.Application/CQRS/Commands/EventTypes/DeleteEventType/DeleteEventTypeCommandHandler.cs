using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.EventTypes.DeleteEventType;

public class DeleteEventTypeCommandHandler(
    IEventTypeCommandRepository commandRepository,
    ILogger<DeleteEventTypeCommandHandler> logger)
    : IRequestHandler<DeleteEventTypeCommand, Result>
{
    public async Task<Result> Handle(DeleteEventTypeCommand request, CancellationToken token)
    {
        var deleted = await commandRepository.Delete(request.Id, token);

        if (!deleted.IsSuccess)
            logger.LogWarning("Event type {0} not deleted: {1}", request.Id, deleted.Error.Message);
        else
            logger.LogInformation("Event type {0} deleted", request.Id);

        return deleted;
    }
}
