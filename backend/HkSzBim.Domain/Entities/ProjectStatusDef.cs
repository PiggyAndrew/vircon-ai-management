namespace HkSzBim.Domain.Entities;

/// <summary>项目状态定义（可配置，替代旧 ProjectStatus 枚举）。</summary>
public class ProjectStatusDef
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#909399";
}