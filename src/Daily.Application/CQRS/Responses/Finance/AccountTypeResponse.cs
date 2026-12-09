using Daily.Domain.Entities;

namespace Daily.Application.CQRS.Responses.Finance;

public class AccountTypeResponse
{
    public long Id { get; private set; }
    public string Title { get; private set; } = string.Empty;

    public static AccountTypeResponse From(AccountType type)
    {
        return new AccountTypeResponse
        {
            Id = type.Id,
            Title = type.Title
        };
    }

    public static AccountTypeResponse From(long id, string title)
    {
        return new AccountTypeResponse
        {
            Id = id,
            Title = title
        };
    }
}
