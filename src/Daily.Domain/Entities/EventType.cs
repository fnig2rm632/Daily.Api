using Daily.Domain.Common;

namespace Daily.Domain.Entities;

public sealed class EventType : Entity<long>
{
    private const int MaxTitleLength = 100;
    private const int MaxSymbolLength = 8;

    public string Title { get; private set; } = string.Empty;
    public string Symbol { get; private set; } = "•";

    private EventType(long id, string title, string symbol) : base(id)
    {
        Title = title;
        Symbol = symbol;
    }

    private EventType() { }

    public static Result<EventType> Create(string title, string symbol)
    {
        var validation = Validate(title, symbol);

        if (!validation.IsSuccess)
            return validation.Error;

        return new EventType(0, title, symbol);
    }

    public static Result<EventType> Create(long id, string title, string symbol)
    {
        if (id <= 0)
            return Error.EventType.EmptyId;

        var validation = Validate(title, symbol);

        if (!validation.IsSuccess)
            return validation.Error;

        return new EventType(id, title, symbol);
    }

    public Result Change(string title, string symbol)
    {
        var validation = Validate(title, symbol);

        if (!validation.IsSuccess)
            return validation.Error;

        Title = title;
        Symbol = symbol;

        return Result.Success();
    }

    private static Result Validate(string title, string symbol)
    {
        if (string.IsNullOrWhiteSpace(title))
            return Error.EventType.EmptyTitle;

        if (title.Length > MaxTitleLength)
            return Error.EventType.TitleTooLong(MaxTitleLength);

        if (string.IsNullOrWhiteSpace(symbol))
            return Error.EventType.EmptySymbol;

        if (symbol.Length > MaxSymbolLength)
            return Error.EventType.SymbolTooLong(MaxSymbolLength);

        return Result.Success();
    }
}
