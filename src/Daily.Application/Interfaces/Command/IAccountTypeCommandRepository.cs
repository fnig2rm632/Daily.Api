using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Command;

public interface IAccountTypeCommandRepository
{
    Task<Result<long>> Add(AccountType type, CancellationToken token);
    Task<Result> Update(AccountType type, CancellationToken token);
    Task<Result> Delete(long id, CancellationToken token);
}
