namespace Daily.Application.CQRS.Responses.Finance;

public class PayDayResponse
{
    public Guid UserId { get; private set; }
    public DateOnly Date { get; private set; }
    public decimal Amount { get; private set; }

    public static PayDayResponse From(Guid userId, DateOnly date, decimal amount)
    {
        return new PayDayResponse
        {
            UserId = userId,
            Date = date,
            Amount = amount
        };
    }
}
