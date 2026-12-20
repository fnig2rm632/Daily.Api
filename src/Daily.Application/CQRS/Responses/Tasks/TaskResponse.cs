using Daily.Domain.Entities;

namespace Daily.Application.CQRS.Responses.Tasks;

public class TaskResponse
{
    public long Id { get; private set; }
    public long TaskTypeId { get; private set; }
    public string TaskTypeTitle { get; private set; } = string.Empty;
    public StatusType Status { get; private set; }
    public Guid PerformerId { get; private set; }
    public Guid CreatorId { get; private set; }
    public DateOnly? DueDate { get; private set; }
    public short Priority { get; private set; }
    public short Complexity { get; private set; }
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompleteAt { get; private set; }
    public Guid? CompletedBy { get; private set; }
}
