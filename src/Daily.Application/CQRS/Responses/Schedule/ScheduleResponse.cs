namespace Daily.Application.CQRS.Responses.Schedule;

public class ScheduleResponse
{
    public Guid UserId { get; private set; }
    public DateOnly StartDate { get; private set; }
    public short WeekendDay { get; private set; }
    public short JobDay { get; private set; }

    public static ScheduleResponse From(Guid userId, DateOnly startDate, short weekendDay, short jobDay)
    {
        return new ScheduleResponse
        {
            UserId = userId,
            StartDate = startDate,
            WeekendDay = weekendDay,
            JobDay = jobDay
        };
    }
}
