using Daily.Domain.Common;

namespace Daily.Domain.Entities;

public sealed class ScheduleException : Entity<long>
{
    private const int MaxNoteLength = 255;

    public Guid UserId { get; private set; }
    public DateOnly Date { get; private set; }
    public ExceptionKind Kind { get; private set; }
    public string? Note { get; private set; }

    private ScheduleException(long id, Guid userId, DateOnly date, ExceptionKind kind, string? note) : base(id)
    {
        UserId = userId;
        Date = date;
        Kind = kind;
        Note = note;
    }

    private ScheduleException() { }

    public static Result<ScheduleException> Create(Guid userId, DateOnly date, ExceptionKind kind, string? note = null)
    {
        var validation = Validate(userId, date, kind, note);

        if (!validation.IsSuccess)
            return validation.Error;

        return new ScheduleException(0, userId, date, kind, note);
    }

    public static Result<ScheduleException> Create(long id, Guid userId, DateOnly date, ExceptionKind kind, string? note = null)
    {
        if (id <= 0)
            return Error.Schedule.ExceptionNotFound;

        var validation = Validate(userId, date, kind, note);

        if (!validation.IsSuccess)
            return validation.Error;

        return new ScheduleException(id, userId, date, kind, note);
    }

    public Result ChangeNote(string? note)
    {
        if (note is not null && note.Length > MaxNoteLength)
            return Error.Schedule.NoteTooLong(MaxNoteLength);

        Note = note;

        return Result.Success();
    }

    private static Result Validate(Guid userId, DateOnly date, ExceptionKind kind, string? note)
    {
        if (userId == Guid.Empty)
            return Error.Schedule.EmptyUserId;

        if (date == default)
            return Error.Schedule.EmptyDate;

        if (!Enum.IsDefined(kind))
            return Error.Schedule.EmptyKind;

        if (note is not null && note.Length > MaxNoteLength)
            return Error.Schedule.NoteTooLong(MaxNoteLength);

        return Result.Success();
    }
}
