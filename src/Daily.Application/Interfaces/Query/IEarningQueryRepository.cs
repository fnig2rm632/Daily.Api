using Daily.Application.CQRS.Queries.Finance.GetEarnings;
using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;

namespace Daily.Application.Interfaces.Query;

public interface IEarningQueryRepository
{
    Task<Result<List<EarningResponse>>> GetList(EarningFilter filter, CancellationToken token);
}
