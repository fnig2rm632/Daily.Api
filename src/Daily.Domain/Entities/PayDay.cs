using Daily.Domain.Common;

namespace Daily.Domain.Entities;

public sealed class PayDay : Entity<Guid>
{
    public DateOnly Date { get; private set; }
    public decimal Amount { get; private set; }

    private PayDay(Guid userId, DateOnly date, decimal amount) : base(userId)
    {
        Date = date;
        Amount = amount;
    }

    private PayDay() { }

    public static Result<PayDay> Create(Guid userId, DateOnly date, decimal amount)
    {
        if (userId == Guid.Empty)
            return Error.Finance.EmptyUserId;

        if (date == default)
            return Error.Finance.EmptyDate;

        if (amount < 0)
            return Error.Finance.AmountNegative;

        return new PayDay(userId, date, amount);
    }

    public Result ChangeAmount(decimal amount)
    {
        if (amount < 0)
            return Error.Finance.AmountNegative;

        Amount = amount;

        return Result.Success();
    }
}
