namespace Daily.Application.CQRS.Responses.Schedule;

public class ScheduleExceptionResponse
{
    public long Id { get; private set; }
    public Guid UserId { get; private set; }
    public DateOnly Date { get; private set; }
    public string Kind { get; private set; } = string.Empty;
    public string? Note { get; private set; }

    public static ScheduleExceptionResponse From(long id, Guid userId, DateOnly date, string kind, string? note)
    {
        return new ScheduleExceptionResponse
        {
            Id = id,
            UserId = userId,
            Date = date,
            Kind = kind,
            Note = note
        };
    }
}
