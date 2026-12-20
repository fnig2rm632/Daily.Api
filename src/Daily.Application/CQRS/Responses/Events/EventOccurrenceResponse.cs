namespace Daily.Application.CQRS.Responses.Events;

public class EventOccurrenceResponse
{
    public long EventId { get; private set; }
    public DateOnly Date { get; private set; }
    public string? Title { get; private set; }
    public string EventTypeTitle { get; private set; } = string.Empty;
    public string Symbol { get; private set; } = string.Empty;
    public decimal? Amount { get; private set; }
}
