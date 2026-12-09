namespace Daily.Api.Contracts.Finance;

public record CreateEarningRequest(
    DateOnly Date,
    long EarningTypeId,
    long AccountInId,
    long AccountOutId,
    decimal Cost,
    string? Description);
