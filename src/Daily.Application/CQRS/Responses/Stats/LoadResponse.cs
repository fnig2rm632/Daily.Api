namespace Daily.Application.CQRS.Responses.Stats;

public class LoadResponse
{
    public Guid UserId { get; private set; }
    public string Login { get; private set; } = string.Empty;
    public long CompletedCount { get; private set; }
    public long CompletedComplexity { get; private set; }
    public long OpenCount { get; private set; }
    public long OpenComplexity { get; private set; }
}
