using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Finance.GetAccountTypes;

public record GetAccountTypesQuery : IRequest<Result<List<AccountTypeResponse>>>;
