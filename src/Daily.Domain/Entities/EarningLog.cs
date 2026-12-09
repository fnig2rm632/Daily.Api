using Daily.Domain.Common;

namespace Daily.Domain.Entities;

public sealed class EarningLog : Entity<long>
{
    private const int MaxDescriptionLength = 255;

    public DateOnly Date { get; private set; }
    public long EarningTypeId { get; private set; }
    public Guid UserId { get; private set; }
    public long AccountInId { get; private set; }
    public long AccountOutId { get; private set; }
    public decimal Cost { get; private set; }
    public string? Description { get; private set; }

    private EarningLog(
        long id,
        DateOnly date,
        long earningTypeId,
        Guid userId,
        long accountInId,
        long accountOutId,
        decimal cost,
        string? description) : base(id)
    {
        Date = date;
        EarningTypeId = earningTypeId;
        UserId = userId;
        AccountInId = accountInId;
        AccountOutId = accountOutId;
        Cost = cost;
        Description = description;
    }

    private EarningLog() { }

    public static Result<EarningLog> Create(
        DateOnly date,
        long earningTypeId,
        Guid userId,
        long accountInId,
        long accountOutId,
        decimal cost,
        string? description = null)
    {
        var validation = Validate(date, earningTypeId, userId, accountInId, accountOutId, cost, description);

        if (!validation.IsSuccess)
            return validation.Error;

        return new EarningLog(0, date, earningTypeId, userId, accountInId, accountOutId, cost, description);
    }

    public static Result<EarningLog> Create(
        long id,
        DateOnly date,
        long earningTypeId,
        Guid userId,
        long accountInId,
        long accountOutId,
        decimal cost,
        string? description = null)
    {
        if (id <= 0)
            return Error.Finance.EntryNotFound;

        var validation = Validate(date, earningTypeId, userId, accountInId, accountOutId, cost, description);

        if (!validation.IsSuccess)
            return validation.Error;

        return new EarningLog(id, date, earningTypeId, userId, accountInId, accountOutId, cost, description);
    }

    public Result ChangeCost(decimal cost)
    {
        if (cost <= 0)
            return Error.Finance.CostNotPositive;

        Cost = cost;

        return Result.Success();
    }

    public Result ChangeDescription(string? description)
    {
        if (description is not null && description.Length > MaxDescriptionLength)
            return Error.Finance.DescriptionTooLong(MaxDescriptionLength);

        Description = description;

        return Result.Success();
    }

    private static Result Validate(
        DateOnly date,
        long earningTypeId,
        Guid userId,
        long accountInId,
        long accountOutId,
        decimal cost,
        string? description)
    {
        if (date == default)
            return Error.Finance.EmptyDate;

        if (earningTypeId <= 0)
            return Error.Finance.EmptyTypeId;

        if (userId == Guid.Empty)
            return Error.Finance.EmptyUserId;

        if (accountInId <= 0 || accountOutId <= 0)
            return Error.Finance.EmptyTypeId;

        if (cost <= 0)
            return Error.Finance.CostNotPositive;

        if (description is not null && description.Length > MaxDescriptionLength)
            return Error.Finance.DescriptionTooLong(MaxDescriptionLength);

        return Result.Success();
    }
}
