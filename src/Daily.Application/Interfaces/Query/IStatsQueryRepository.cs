using Daily.Application.CQRS.Responses.Stats;
using Daily.Domain.Common;

namespace Daily.Application.Interfaces.Query;

public interface IStatsQueryRepository
{
    Task<Result<List<LoadResponse>>> GetLoad(DateOnly from, DateOnly to, CancellationToken token);
    Task<Result<List<BreakdownResponse>>> GetBreakdown(DateOnly from, DateOnly to, string groupBy, CancellationToken token);
}
