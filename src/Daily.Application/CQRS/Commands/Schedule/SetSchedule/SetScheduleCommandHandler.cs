using Daily.Application.CQRS.Responses.Schedule;
using Daily.Application.Interfaces.Command;
using Daily.Application.Interfaces.Query;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Daily.Application.CQRS.Commands.Schedule.SetSchedule;

public class SetScheduleCommandHandler(
    IUserQueryRepository userQueryRepository,
    IScheduleCommandRepository commandRepository,
    ILogger<SetScheduleCommandHandler> logger)
    : IRequestHandler<SetScheduleCommand, Result<ScheduleResponse>>
{
    public async Task<Result<ScheduleResponse>> Handle(SetScheduleCommand request, CancellationToken token)
    {
        var user = await userQueryRepository.GetById(request.UserId, token);

        if (!user.IsSuccess)
        {
            logger.LogWarning("Schedule rejected: user {0} not found", request.UserId);

            return user.Error;
        }

        var schedule = UserSchedule.Create(request.UserId, request.StartDate, request.WeekendDay, request.JobDay);

        if (!schedule.IsSuccess)
        {
            logger.LogWarning("Schedule of user {0} rejected: {1}", request.UserId, schedule.Error.Message);

            return schedule.Error;
        }

        var saved = await commandRepository.UpsertSchedule(schedule.Value!, token);

        if (!saved.IsSuccess)
        {
            logger.LogWarning("Schedule of user {0} not saved: {1}", request.UserId, saved.Error.Message);

            return saved.Error;
        }

        logger.LogInformation("Schedule of user {0} saved: {1}/{2} from {3}",
            request.UserId, request.JobDay, request.WeekendDay, request.StartDate);

        return ScheduleResponse.From(request.UserId, request.StartDate, request.WeekendDay, request.JobDay);
    }
}
