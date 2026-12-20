using Daily.Application.CQRS.Responses.Events;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Events.GetEvents;

public class GetEventsQueryHandler(IEventQueryRepository repository, ILogger<GetEventsQueryHandler> logger)
    : IRequestHandler<GetEventsQuery, Result<List<EventResponse>>>
{
    public async Task<Result<List<EventResponse>>> Handle(GetEventsQuery request, CancellationToken token)
    {
        var events = await repository.GetList(request.UserId, token);

        if (!events.IsSuccess)
            logger.LogWarning("Events not received: {0}", events.Error.Message);
        else
            logger.LogInformation("Events received: {0}", events.Value!.Count);

        return events;
    }
}
