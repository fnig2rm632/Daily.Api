using Daily.Application.CQRS.Responses.Events;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.EventTypes.GetEventTypes;

public class GetEventTypesQueryHandler(IEventTypeQueryRepository repository, ILogger<GetEventTypesQueryHandler> logger)
    : IRequestHandler<GetEventTypesQuery, Result<List<EventTypeResponse>>>
{
    public async Task<Result<List<EventTypeResponse>>> Handle(GetEventTypesQuery request, CancellationToken token)
    {
        var types = await repository.GetAll(token);

        if (!types.IsSuccess)
            logger.LogWarning("Event types not received: {0}", types.Error.Message);
        else
            logger.LogInformation("Event types received: {0}", types.Value!.Count);

        return types;
    }
}
