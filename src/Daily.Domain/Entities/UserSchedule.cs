using Daily.Domain.Common;

namespace Daily.Domain.Entities;

public sealed class UserSchedule : Entity<Guid>
{
    public DateOnly StartDate { get; private set; }
    public short WeekendDay { get; private set; }
    public short JobDay { get; private set; }

    private UserSchedule(Guid userId, DateOnly startDate, short weekendDay, short jobDay) : base(userId)
    {
        StartDate = startDate;
        WeekendDay = weekendDay;
        JobDay = jobDay;
    }

    private UserSchedule() { }

    public static Result<UserSchedule> Create(Guid userId, DateOnly startDate, short weekendDay, short jobDay)
    {
        if (userId == Guid.Empty)
            return Error.Schedule.EmptyUserId;

        if (weekendDay < 1)
            return Error.Schedule.WeekendTooShort;

        if (jobDay < 0)
            return Error.Schedule.JobDayNegative;

        return new UserSchedule(userId, startDate, weekendDay, jobDay);
    }

    public Result Reschedule(DateOnly startDate, short weekendDay, short jobDay)
    {
        if (weekendDay < 1)
            return Error.Schedule.WeekendTooShort;

        if (jobDay < 0)
            return Error.Schedule.JobDayNegative;

        StartDate = startDate;
        WeekendDay = weekendDay;
        JobDay = jobDay;

        return Result.Success();
    }

    public bool IsDayOff(DateOnly date)
    {
        var cycleLength = JobDay + WeekendDay;

        if (cycleLength <= 0)
            return false;

        var offset = date.DayNumber - StartDate.DayNumber;

        if (offset < 0)
            return false;

        return offset % cycleLength >= JobDay;
    }
}
