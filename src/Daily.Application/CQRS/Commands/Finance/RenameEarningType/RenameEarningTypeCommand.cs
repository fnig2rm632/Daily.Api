using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Finance.RenameEarningType;

public record RenameEarningTypeCommand(long Id, string Title) : IRequest<Result>;
