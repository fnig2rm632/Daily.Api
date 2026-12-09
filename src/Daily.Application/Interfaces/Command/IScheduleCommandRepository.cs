using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Command;

public interface IScheduleCommandRepository
{
    Task<Result> UpsertSchedule(UserSchedule schedule, CancellationToken token);
    Task<Result<long>> AddException(ScheduleException exception, CancellationToken token);
    Task<Result> DeleteException(Guid userId, DateOnly date, CancellationToken token);
}
