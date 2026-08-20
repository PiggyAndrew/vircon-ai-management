using HkSzBim.Application.Common;
using HkSzBim.Domain.Enums;

namespace HkSzBim.Application.DTOs;

public class CreateTaskRequest
{
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal StdHours { get; set; }
    public DateTime SlaDeadline { get; set; }
}

public class UpdateTaskRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public decimal? StdHours { get; set; }
    public DateTime? SlaDeadline { get; set; }
}

public class AssignTaskRequest
{
    public Guid AssigneeId { get; set; }
}

public class UpdateTaskStatusRequest
{
    [System.Text.Json.Serialization.JsonConverter(typeof(TaskStateJsonConverter))]
    public TaskState Status { get; set; }
}

public class TaskListQuery
{
    public int? ProjectId { get; set; }
    public Guid? AssigneeId { get; set; }
    public TaskState? Status { get; set; }
}

public class ProjectBriefDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class TaskCardDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal StdHours { get; set; }
    public Guid? AssignedToId { get; set; }
    public string? AssigneeName { get; set; }
    public TaskState TaskStatus { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public DateTime SlaDeadline { get; set; }
    public bool DocReadinessGateOk { get; set; }
    public int? ReadinessAtCreation { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsOverdue { get; set; }
    public ProjectBriefDto? Project { get; set; }
}

public class AssigneeInfo
{
    public Guid UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? TeamId { get; set; }
}