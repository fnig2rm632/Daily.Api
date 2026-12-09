using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.Tasks.CompleteTask;

public record CompleteTaskCommand(long Id, Guid CompletedBy) : IRequest<Result>;
