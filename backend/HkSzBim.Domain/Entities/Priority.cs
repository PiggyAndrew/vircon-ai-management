namespace HkSzBim.Domain.Entities;

/// <summary>优先级（对齐 OpenProject Priority，含排序位置）。</summary>
public class Priority
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Position { get; set; }
}