using Daily.Domain.Common;

namespace Daily.Domain.Entities;

public sealed class EarningType : Entity<long>
{
    private const int MaxTitleLength = 100;

    public string Title { get; private set; } = string.Empty;

    private EarningType(long id, string title) : base(id)
    {
        Title = title;
    }

    private EarningType() { }

    public static Result<EarningType> Create(string title)
    {
        var validation = Validate(title);

        if (!validation.IsSuccess)
            return validation.Error;

        return new EarningType(0, title);
    }

    public static Result<EarningType> Create(long id, string title)
    {
        if (id <= 0)
            return Error.Finance.TypeNotFound;

        var validation = Validate(title);

        if (!validation.IsSuccess)
            return validation.Error;

        return new EarningType(id, title);
    }

    public Result ChangeTitle(string title)
    {
        var validation = Validate(title);

        if (!validation.IsSuccess)
            return validation.Error;

        Title = title;

        return Result.Success();
    }

    private static Result Validate(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return Error.Finance.EmptyTitle;

        if (title.Length > MaxTitleLength)
            return Error.Finance.TitleTooLong(MaxTitleLength);

        return Result.Success();
    }
}
