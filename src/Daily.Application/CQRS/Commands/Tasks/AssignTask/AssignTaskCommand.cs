using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Tasks.AssignTask;

public record AssignTaskCommand(long Id, Guid PerformerId) : IRequest<Result>;
