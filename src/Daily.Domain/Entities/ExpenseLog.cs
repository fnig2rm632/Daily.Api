using Daily.Domain.Common;

namespace Daily.Domain.Entities;

public sealed class ExpenseLog : Entity<long>
{
    private const int MaxDescriptionLength = 255;

    public DateOnly Date { get; private set; }
    public long ExpenseTypeId { get; private set; }
    public Guid UserId { get; private set; }
    public decimal Cost { get; private set; }
    public string? Description { get; private set; }

    private ExpenseLog(
        long id,
        DateOnly date,
        long expenseTypeId,
        Guid userId,
        decimal cost,
        string? description) : base(id)
    {
        Date = date;
        ExpenseTypeId = expenseTypeId;
        UserId = userId;
        Cost = cost;
        Description = description;
    }

    private ExpenseLog() { }

    public static Result<ExpenseLog> Create(DateOnly date, long expenseTypeId, Guid userId, decimal cost, string? description = null)
    {
        var validation = Validate(date, expenseTypeId, userId, cost, description);

        if (!validation.IsSuccess)
            return validation.Error;

        return new ExpenseLog(0, date, expenseTypeId, userId, cost, description);
    }

    public static Result<ExpenseLog> Create(
        long id,
        DateOnly date,
        long expenseTypeId,
        Guid userId,
        decimal cost,
        string? description = null)
    {
        if (id <= 0)
            return Error.Finance.EntryNotFound;

        var validation = Validate(date, expenseTypeId, userId, cost, description);

        if (!validation.IsSuccess)
            return validation.Error;

        return new ExpenseLog(id, date, expenseTypeId, userId, cost, description);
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

    private static Result Validate(DateOnly date, long expenseTypeId, Guid userId, decimal cost, string? description)
    {
        if (date == default)
            return Error.Finance.EmptyDate;

        if (expenseTypeId <= 0)
            return Error.Finance.EmptyTypeId;

        if (userId == Guid.Empty)
            return Error.Finance.EmptyUserId;

        if (cost <= 0)
            return Error.Finance.CostNotPositive;

        if (description is not null && description.Length > MaxDescriptionLength)
            return Error.Finance.DescriptionTooLong(MaxDescriptionLength);

        return Result.Success();
    }
}
