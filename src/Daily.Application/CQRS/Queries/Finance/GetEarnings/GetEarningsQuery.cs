using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Finance.GetEarnings;

public record GetEarningsQuery(EarningFilter Filter) : IRequest<Result<List<EarningResponse>>>;
