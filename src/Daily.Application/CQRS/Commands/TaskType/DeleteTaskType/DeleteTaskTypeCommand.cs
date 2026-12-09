using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.TaskType.DeleteTaskType;

public record DeleteTaskTypeCommand(long Id) : IRequest<Result>;
