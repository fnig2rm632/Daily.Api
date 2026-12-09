namespace Daily.Application.CQRS.Responses.Schedule;

public class CalendarDayResponse
{
    public DateOnly Date { get; private set; }
    public bool DayOff { get; private set; }
    public string Source { get; private set; } = string.Empty;
}
