namespace Daily.Application.CQRS.Queries.Finance.GetExpenses;

public record ExpenseFilter(DateOnly From, DateOnly To, Guid? UserId, long? ExpenseTypeId);
