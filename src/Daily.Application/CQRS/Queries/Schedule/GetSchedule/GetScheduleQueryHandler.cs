using Daily.Application.CQRS.Responses.Schedule;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Queries.Schedule.GetSchedule;

public class GetScheduleQueryHandler(IScheduleQueryRepository repository, ILogger<GetScheduleQueryHandler> logger)
    : IRequestHandler<GetScheduleQuery, Result<ScheduleResponse>>
{
    public async Task<Result<ScheduleResponse>> Handle(GetScheduleQuery request, CancellationToken token)
    {
        if (request.UserId == Guid.Empty)
        {
            logger.LogWarning("Schedule requested for empty user id");

            return Error.User.EmptyId;
        }

        var schedule = await repository.GetSchedule(request.UserId, token);

        if (!schedule.IsSuccess)
            logger.LogWarning("Schedule of user {0} not received: {1}", request.UserId, schedule.Error.Message);
        else
            logger.LogInformation("Schedule of user {0} received", request.UserId);

        return schedule;
    }
}
