using Daily.Domain.Entities;

namespace Daily.Application.CQRS.Responses.Finance;

public class ExpenseTypeResponse
{
    public long Id { get; private set; }
    public string Title { get; private set; } = string.Empty;

    public static ExpenseTypeResponse From(ExpenseType type)
    {
        return new ExpenseTypeResponse
        {
            Id = type.Id,
            Title = type.Title
        };
    }

    public static ExpenseTypeResponse From(long id, string title)
    {
        return new ExpenseTypeResponse
        {
            Id = id,
            Title = title
        };
    }
}
