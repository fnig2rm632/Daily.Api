using Daily.Application.CQRS.Responses.Events;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Events.GetEventOccurrences;

public class GetEventOccurrencesQueryHandler(IEventQueryRepository repository, ILogger<GetEventOccurrencesQueryHandler> logger)
    : IRequestHandler<GetEventOccurrencesQuery, Result<List<EventOccurrenceResponse>>>
{
    private const int MaxPeriodDays = 366;

    public async Task<Result<List<EventOccurrenceResponse>>> Handle(GetEventOccurrencesQuery request, CancellationToken token)
    {
        if (request.From > request.To)
            return Error.Common.InvalidDateRange;

        if (request.To.DayNumber - request.From.DayNumber > MaxPeriodDays)
            return Error.Common.PeriodTooLong(MaxPeriodDays);

        var occurrences = await repository.GetOccurrences(request.UserId, request.From, request.To, token);

        if (!occurrences.IsSuccess)
            logger.LogWarning("Event occurrences not received: {0}", occurrences.Error.Message);
        else
            logger.LogInformation("Event occurrences received: {0}", occurrences.Value!.Count);

        return occurrences;
    }
}
