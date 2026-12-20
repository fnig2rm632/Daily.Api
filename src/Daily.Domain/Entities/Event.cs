using Daily.Domain.Common;

namespace Daily.Domain.Entities;

public sealed class Event : Entity<long>
{
    private const int MaxTitleLength = 200;
    private const int MaxNoteLength = 500;
    private const int MaxInterval = 60;

    public long EventTypeId { get; private set; }
    public Guid UserId { get; private set; }
    public string? Title { get; private set; }
    public DateOnly StartDate { get; private set; }
    public EventRepeatKind RepeatKind { get; private set; }
    public short RepeatInterval { get; private set; }
    public DateOnly? EndDate { get; private set; }
    public string? Note { get; private set; }
    public decimal? Amount { get; private set; }
    public long? ExpenseTypeId { get; private set; }

    private Event(
        long id,
        long eventTypeId,
        Guid userId,
        string? title,
        DateOnly startDate,
        EventRepeatKind repeatKind,
        short repeatInterval,
        DateOnly? endDate,
        string? note,
        decimal? amount,
        long? expenseTypeId) : base(id)
    {
        EventTypeId = eventTypeId;
        UserId = userId;
        Title = title;
        StartDate = startDate;
        RepeatKind = repeatKind;
        RepeatInterval = repeatInterval;
        EndDate = endDate;
        Note = note;
        Amount = amount;
        ExpenseTypeId = expenseTypeId;
    }

    private Event() { }

    public static Result<Event> Create(
        long eventTypeId,
        Guid userId,
        string? title,
        DateOnly startDate,
        EventRepeatKind repeatKind,
        short repeatInterval,
        DateOnly? endDate,
        string? note,
        decimal? amount,
        long? expenseTypeId)
    {
        var validation = Validate(eventTypeId, userId, title, startDate, repeatInterval, endDate, note, amount, expenseTypeId);

        if (!validation.IsSuccess)
            return validation.Error;

        return new Event(0, eventTypeId, userId, title, startDate, repeatKind, repeatInterval, endDate, note, amount, expenseTypeId);
    }

    public static Result<Event> Create(
        long id,
        long eventTypeId,
        Guid userId,
        string? title,
        DateOnly startDate,
        EventRepeatKind repeatKind,
        short repeatInterval,
        DateOnly? endDate,
        string? note,
        decimal? amount,
        long? expenseTypeId)
    {
        if (id <= 0)
            return Error.Event.EmptyId;

        var validation = Validate(eventTypeId, userId, title, startDate, repeatInterval, endDate, note, amount, expenseTypeId);

        if (!validation.IsSuccess)
            return validation.Error;

        return new Event(id, eventTypeId, userId, title, startDate, repeatKind, repeatInterval, endDate, note, amount, expenseTypeId);
    }

    public Result Change(
        long eventTypeId,
        string? title,
        DateOnly startDate,
        EventRepeatKind repeatKind,
        short repeatInterval,
        DateOnly? endDate,
        string? note,
        decimal? amount,
        long? expenseTypeId)
    {
        var validation = Validate(eventTypeId, UserId, title, startDate, repeatInterval, endDate, note, amount, expenseTypeId);

        if (!validation.IsSuccess)
            return validation.Error;

        EventTypeId = eventTypeId;
        Title = title;
        StartDate = startDate;
        RepeatKind = repeatKind;
        RepeatInterval = repeatInterval;
        EndDate = endDate;
        Note = note;
        Amount = amount;
        ExpenseTypeId = expenseTypeId;

        return Result.Success();
    }

    public bool OccursOn(DateOnly date)
    {
        if (date < StartDate)
            return false;

        if (EndDate is not null && date > EndDate.Value)
            return false;

        if (RepeatKind == EventRepeatKind.None)
            return date == StartDate;

        if (RepeatKind == EventRepeatKind.Weekly)
            return (date.DayNumber - StartDate.DayNumber) % (7 * RepeatInterval) == 0;

        if (date.Day != StartDate.Day)
            return false;

        var months = (date.Year - StartDate.Year) * 12 + (date.Month - StartDate.Month);

        return months >= 0 && months % RepeatInterval == 0;
    }

    private static Result Validate(
        long eventTypeId,
        Guid userId,
        string? title,
        DateOnly startDate,
        short repeatInterval,
        DateOnly? endDate,
        string? note,
        decimal? amount,
        long? expenseTypeId)
    {
        if (eventTypeId <= 0)
            return Error.Event.EmptyEventTypeId;

        if (userId == Guid.Empty)
            return Error.Event.EmptyUserId;

        if (startDate == default)
            return Error.Event.EmptyStartDate;

        if (repeatInterval < 1 || repeatInterval > MaxInterval)
            return Error.Event.IntervalOutOfRange;

        if (endDate is not null && endDate < startDate)
            return Error.Event.EndBeforeStart;

        if (title is not null && title.Length > MaxTitleLength)
            return Error.Event.TitleTooLong(MaxTitleLength);

        if (note is not null && note.Length > MaxNoteLength)
            return Error.Event.NoteTooLong(MaxNoteLength);

        if (amount is not null && amount <= 0)
            return Error.Event.AmountOutOfRange;

        if ((amount is null) != (expenseTypeId is null))
            return Error.Event.ExpenseBindingInvalid;

        return Result.Success();
    }
}
