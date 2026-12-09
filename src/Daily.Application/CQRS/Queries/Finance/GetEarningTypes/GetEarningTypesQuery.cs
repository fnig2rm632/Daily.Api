using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Finance.GetEarningTypes;

public record GetEarningTypesQuery : IRequest<Result<List<EarningTypeResponse>>>;
