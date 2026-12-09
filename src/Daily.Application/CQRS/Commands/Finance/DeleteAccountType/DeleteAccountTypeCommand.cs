using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.DeleteAccountType;

public record DeleteAccountTypeCommand(long Id) : IRequest<Result>;
