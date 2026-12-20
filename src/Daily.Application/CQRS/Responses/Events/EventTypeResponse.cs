using EventTypeEntity = Daily.Domain.Entities.EventType;

namespace Daily.Application.CQRS.Responses.Events;

public class EventTypeResponse
{
    public long Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Symbol { get; private set; } = string.Empty;

    public static EventTypeResponse From(EventTypeEntity eventType)
    {
        return new EventTypeResponse
        {
            Id = eventType.Id,
            Title = eventType.Title,
            Symbol = eventType.Symbol
        };
    }

    public static EventTypeResponse From(long id, string title, string symbol)
    {
        return new EventTypeResponse
        {
            Id = id,
            Title = title,
            Symbol = symbol
        };
    }
}
