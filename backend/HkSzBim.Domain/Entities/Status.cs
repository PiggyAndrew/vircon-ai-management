namespace HkSzBim.Domain.Entities;

/// <summary>可配置状态（对齐 OpenProject Status，替代硬编码任务状态机）。</summary>
public class Status
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsClosed { get; set; }
    public bool IsDefault { get; set; }
    public string Color { get; set; } = "#909399";
}