namespace Daily.Application.CQRS.Responses.Stats;

public class BreakdownResponse
{
    public string Title { get; private set; } = string.Empty;
    public long Count { get; private set; }
}
