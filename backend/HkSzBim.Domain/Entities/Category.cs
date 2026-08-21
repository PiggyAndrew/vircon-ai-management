namespace HkSzBim.Domain.Entities;

/// <summary>类别（项目级分类，如 建模/协调/结构）。</summary>
public class Category
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
}