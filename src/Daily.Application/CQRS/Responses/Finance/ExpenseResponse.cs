namespace Daily.Application.CQRS.Responses.Finance;

public class ExpenseResponse
{
    public long Id { get; private set; }
    public DateOnly Date { get; private set; }
    public long ExpenseTypeId { get; private set; }
    public string ExpenseTypeTitle { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }
    public decimal Cost { get; private set; }
    public string? Description { get; private set; }

    public static ExpenseResponse From(
        long id,
        DateOnly date,
        long expenseTypeId,
        string expenseTypeTitle,
        Guid userId,
        decimal cost,
        string? description)
    {
        return new ExpenseResponse
        {
            Id = id,
            Date = date,
            ExpenseTypeId = expenseTypeId,
            ExpenseTypeTitle = expenseTypeTitle,
            UserId = userId,
            Cost = cost,
            Description = description
        };
    }
}
