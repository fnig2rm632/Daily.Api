namespace Daily.Application.CQRS.Responses.Finance;

public class EarningResponse
{
    public long Id { get; private set; }
    public DateOnly Date { get; private set; }
    public long EarningTypeId { get; private set; }
    public string EarningTypeTitle { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }
    public long AccountInId { get; private set; }
    public long AccountOutId { get; private set; }
    public decimal Cost { get; private set; }
    public string? Description { get; private set; }

    public static EarningResponse From(
        long id,
        DateOnly date,
        long earningTypeId,
        string earningTypeTitle,
        Guid userId,
        long accountInId,
        long accountOutId,
        decimal cost,
        string? description)
    {
        return new EarningResponse
        {
            Id = id,
            Date = date,
            EarningTypeId = earningTypeId,
            EarningTypeTitle = earningTypeTitle,
            UserId = userId,
            AccountInId = accountInId,
            AccountOutId = accountOutId,
            Cost = cost,
            Description = description
        };
    }
}
