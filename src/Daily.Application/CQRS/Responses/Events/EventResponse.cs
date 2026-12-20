using Daily.Domain.Entities;

namespace Daily.Application.CQRS.Responses.Events;

public class EventResponse
{
    public long Id { get; private set; }
    public long EventTypeId { get; private set; }
    public string EventTypeTitle { get; private set; } = string.Empty;
    public string Symbol { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }
    public string? Title { get; private set; }
    public DateOnly StartDate { get; private set; }
    public EventRepeatKind RepeatKind { get; private set; }
    public short RepeatInterval { get; private set; }
    public DateOnly? EndDate { get; private set; }
    public string? Note { get; private set; }
    public decimal? Amount { get; private set; }
    public long? ExpenseTypeId { get; private set; }
    public string? ExpenseTypeTitle { get; private set; }
}
