using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Query;

public interface IAccountTypeQueryRepository
{
    Task<Result<AccountTypeResponse>> GetById(long id, CancellationToken token);
    Task<Result<List<AccountTypeResponse>>> GetAll(CancellationToken token);
    Task<Result<AccountType>> GetForUpdate(long id, CancellationToken token);
}
