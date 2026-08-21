namespace HkSzBim.Domain.Entities;

/// <summary>
/// 工作包：一模型承载多类型（任务/阶段/里程碑/缺陷/功能/用户故事），
/// 对齐 OpenProject WorkPackage 设计（技术路线V2 §4.1 / 统一契约 §4）。
/// </summary>
public class WorkPackage
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int? ParentId { get; set; }
    public int TypeId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int StatusId { get; set; }
    public int PriorityId { get; set; }
    public Guid? AssigneeId { get; set; }
    public Guid? ResponsibleId { get; set; }
    public Guid AuthorId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public int? DurationDays { get; set; }
    public decimal? EstimatedHours { get; set; }
    public decimal? LoggedHours { get; set; }
    public int PercentDone { get; set; }
    public int? VersionId { get; set; }
    public int? CategoryId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}