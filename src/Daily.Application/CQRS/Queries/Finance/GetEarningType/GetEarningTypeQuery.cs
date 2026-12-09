using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Finance.GetEarningType;

public record GetEarningTypeQuery(long Id) : IRequest<Result<EarningTypeResponse>>;
