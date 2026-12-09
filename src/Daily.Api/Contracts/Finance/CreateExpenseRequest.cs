namespace Daily.Api.Contracts.Finance;

public record CreateExpenseRequest(DateOnly Date, long ExpenseTypeId, decimal Cost, string? Description);
