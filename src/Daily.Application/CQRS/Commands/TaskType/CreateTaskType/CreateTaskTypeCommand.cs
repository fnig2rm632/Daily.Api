using Daily.Application.CQRS.Responses.TaskType;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Commands.TaskType.CreateTaskType;

public record CreateTaskTypeCommand(string Title) : IRequest<Result<TaskTypeResponse>>;
