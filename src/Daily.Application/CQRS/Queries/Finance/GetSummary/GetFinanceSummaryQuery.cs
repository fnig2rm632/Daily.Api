using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Finance.GetSummary;

public record GetFinanceSummaryQuery(DateOnly From, DateOnly To, string GroupBy, string Kind)
    : IRequest<Result<SummaryResponse>>;
