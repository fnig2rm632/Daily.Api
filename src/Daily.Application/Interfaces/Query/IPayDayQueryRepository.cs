using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;

namespace Daily.Application.Interfaces.Query;

public interface IPayDayQueryRepository
{
    Task<Result<List<PayDayResponse>>> GetList(Guid? userId, DateOnly from, DateOnly to, CancellationToken token);
}
