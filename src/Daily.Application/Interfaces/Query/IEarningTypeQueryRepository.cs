using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using Daily.Domain.Entities;

namespace Daily.Application.Interfaces.Query;

public interface IEarningTypeQueryRepository
{
    Task<Result<EarningTypeResponse>> GetById(long id, CancellationToken token);
    Task<Result<List<EarningTypeResponse>>> GetAll(CancellationToken token);
    Task<Result<EarningType>> GetForUpdate(long id, CancellationToken token);
}
