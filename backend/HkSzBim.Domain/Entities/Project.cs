namespace HkSzBim.Domain.Entities;

/// <summary>
/// 项目：项目层级/模板/生命周期（对齐 OpenProject Project 设计，技术路线V2 §4.2）。
/// 原 Code → Identifier（唯一标识，兼飞书订单关联键）；原 Status 枚举 → StatusId（ProjectStatusDef）。
/// </summary>
public class Project
{
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public string Identifier { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? StatusId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsTemplate { get; set; }
    public int? LifecyclePhaseId { get; set; }
    public string? ClientName { get; set; }
    public List<string> EnabledModules { get; set; } = new();
    public bool IsActive { get; set; } = true;
    public DateTime? ArchivedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}