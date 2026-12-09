using Daily.Domain.Entities;

namespace Daily.Application.CQRS.Responses.Finance;

public class EarningTypeResponse
{
    public long Id { get; private set; }
    public string Title { get; private set; } = string.Empty;

    public static EarningTypeResponse From(EarningType type)
    {
        return new EarningTypeResponse
        {
            Id = type.Id,
            Title = type.Title
        };
    }

    public static EarningTypeResponse From(long id, string title)
    {
        return new EarningTypeResponse
        {
            Id = id,
            Title = title
        };
    }
}
