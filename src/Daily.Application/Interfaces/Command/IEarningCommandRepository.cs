using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Command;

public interface IEarningCommandRepository
{
    Task<Result<long>> Add(EarningLog earning, CancellationToken token);
    Task<Result> Delete(long id, CancellationToken token);
}
