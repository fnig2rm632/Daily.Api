using Daily.Application.CQRS.Responses.Events;
using Daily.Domain.Common;
using Daily.Domain.Entities;
using MediatR;

namespace Daily.Application.CQRS.Commands.Events.UpdateEvent;

public record UpdateEventCommand(
    long Id,
    long EventTypeId,
    string? Title,
    DateOnly StartDate,
    EventRepeatKind RepeatKind,
    short RepeatInterval,
    DateOnly? EndDate,
    string? Note,
    decimal? Amount,
    long? ExpenseTypeId) : IRequest<Result<EventResponse>>;
