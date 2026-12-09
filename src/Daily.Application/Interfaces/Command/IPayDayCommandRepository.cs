using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Command;

public interface IPayDayCommandRepository
{
    Task<Result> Upsert(PayDay payDay, CancellationToken token);
    Task<Result> Delete(Guid userId, DateOnly date, CancellationToken token);
}
