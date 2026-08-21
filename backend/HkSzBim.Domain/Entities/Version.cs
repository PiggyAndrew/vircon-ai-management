namespace HkSzBim.Domain.Entities;

/// <summary>版本/迭代（roadmap，项目级）。</summary>
public class Version
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public string? Description { get; set; }
}