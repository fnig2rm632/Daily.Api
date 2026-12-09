namespace Daily.Application.CQRS.Queries.Finance.GetEarnings;

public record EarningFilter(DateOnly From, DateOnly To, Guid? UserId, long? EarningTypeId);
