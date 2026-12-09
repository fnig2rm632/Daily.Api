using Daily.Application.CQRS.Responses.TaskType;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.TaskType.GetTaskType;

public record GetTaskTypeQuery(long Id) : IRequest<Result<TaskTypeResponse>>;
