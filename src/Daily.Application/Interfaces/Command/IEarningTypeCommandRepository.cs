using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Command;

public interface IEarningTypeCommandRepository
{
    Task<Result<long>> Add(EarningType type, CancellationToken token);
    Task<Result> Update(EarningType type, CancellationToken token);
    Task<Result> Delete(long id, CancellationToken token);
}
