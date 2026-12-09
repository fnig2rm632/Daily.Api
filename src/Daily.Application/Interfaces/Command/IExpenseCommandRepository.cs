using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Command;

public interface IExpenseCommandRepository
{
    Task<Result<long>> Add(ExpenseLog expense, CancellationToken token);
    Task<Result> Delete(long id, CancellationToken token);
}
