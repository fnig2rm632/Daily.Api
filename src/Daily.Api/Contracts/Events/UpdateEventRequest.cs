using Daily.Domain.Entities;

namespace Daily.Api.Contracts.Events;

public record UpdateEventRequest(
    long EventTypeId,
    string? Title,
    DateOnly StartDate,
    EventRepeatKind RepeatKind,
    short RepeatInterval,
    DateOnly? EndDate,
    string? Note,
    decimal? Amount,
    long? ExpenseTypeId);
