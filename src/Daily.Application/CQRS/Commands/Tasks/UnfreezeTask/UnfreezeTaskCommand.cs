using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Tasks.UnfreezeTask;

public record UnfreezeTaskCommand(long Id) : IRequest<Result>;
