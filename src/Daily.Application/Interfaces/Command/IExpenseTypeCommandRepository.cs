using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Command;

public interface IExpenseTypeCommandRepository
{
    Task<Result<long>> Add(ExpenseType type, CancellationToken token);
    Task<Result> Update(ExpenseType type, CancellationToken token);
    Task<Result> Delete(long id, CancellationToken token);
}
