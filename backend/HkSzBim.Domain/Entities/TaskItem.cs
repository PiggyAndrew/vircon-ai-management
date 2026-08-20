using HkSzBim.Domain.Enums;

namespace HkSzBim.Domain.Entities;

public class TaskItem
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal StdHours { get; set; }
    public Guid? AssignedToId { get; set; }
    public TaskState TaskStatus { get; set; } = TaskState.Todo;
    public DateTime SlaDeadline { get; set; }
    public bool DocReadinessGateOk { get; set; }
    public int? ReadinessAtCreation { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsOverdue => SlaDeadline < DateTime.UtcNow && TaskStatus != TaskState.Done;
}
