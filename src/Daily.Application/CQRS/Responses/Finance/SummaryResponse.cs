namespace Daily.Application.CQRS.Responses.Finance;

public class SummaryResponse
{
    public DateOnly From { get; private set; }
    public DateOnly To { get; private set; }
    public decimal Total { get; private set; }
    public List<SummaryGroupResponse> Groups { get; private set; } = [];

    public static SummaryResponse Create(DateOnly from, DateOnly to, List<SummaryGroupResponse> groups)
    {
        return new SummaryResponse
        {
            From = from,
            To = to,
            Total = groups.Sum(group => group.Amount),
            Groups = groups
        };
    }
}

public class SummaryGroupResponse
{
    public string Title { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public long Count { get; private set; }
}
