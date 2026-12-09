using Daily.Application.CQRS.Responses.Finance;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.CreateAccountType;

public record CreateAccountTypeCommand(string Title) : IRequest<Result<AccountTypeResponse>>;
