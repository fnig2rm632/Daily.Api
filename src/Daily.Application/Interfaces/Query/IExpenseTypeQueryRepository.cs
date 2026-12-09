using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Query;

public interface IExpenseTypeQueryRepository
{
    Task<Result<ExpenseTypeResponse>> GetById(long id, CancellationToken token);
    Task<Result<List<ExpenseTypeResponse>>> GetAll(CancellationToken token);
    Task<Result<ExpenseType>> GetForUpdate(long id, CancellationToken token);
}
