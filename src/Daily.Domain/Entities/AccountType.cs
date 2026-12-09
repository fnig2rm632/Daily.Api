using Daily.Domain.Common;

namespace Daily.Domain.Entities;

public sealed class AccountType : Entity<long>
{
    private const int MaxTitleLength = 100;

    public string Title { get; private set; } = string.Empty;

    private AccountType(long id, string title) : base(id)
    {
        Title = title;
    }

    private AccountType() { }

    public static Result<AccountType> Create(string title)
    {
        var validation = Validate(title);

        if (!validation.IsSuccess)
            return validation.Error;

        return new AccountType(0, title);
    }

    public static Result<AccountType> Create(long id, string title)
    {
        if (id <= 0)
            return Error.Finance.TypeNotFound;

        var validation = Validate(title);

        if (!validation.IsSuccess)
            return validation.Error;

        return new AccountType(id, title);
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
