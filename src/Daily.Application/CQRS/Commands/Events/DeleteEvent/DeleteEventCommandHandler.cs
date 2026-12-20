using Daily.Application.Interfaces.Command;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Events.DeleteEvent;

public class DeleteEventCommandHandler(
    IEventCommandRepository commandRepository,
    ILogger<DeleteEventCommandHandler> logger)
    : IRequestHandler<DeleteEventCommand, Result>
{
    public async Task<Result> Handle(DeleteEventCommand request, CancellationToken token)
    {
        var deleted = await commandRepository.Delete(request.Id, token);

        if (!deleted.IsSuccess)
            logger.LogWarning("Event {0} not deleted: {1}", request.Id, deleted.Error.Message);
        else
            logger.LogInformation("Event {0} deleted", request.Id);

        return deleted;
    }
}
