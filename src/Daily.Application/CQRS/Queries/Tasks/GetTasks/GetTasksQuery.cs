using Daily.Application.CQRS.Responses.Common;
using Daily.Application.CQRS.Responses.Tasks;
using Daily.Domain.Common;
using MediatR;

namespace Daily.Application.CQRS.Queries.Tasks.GetTasks;

public record GetTasksQuery(TaskFilter Filter) : IRequest<Result<PagedResponse<TaskResponse>>>;
