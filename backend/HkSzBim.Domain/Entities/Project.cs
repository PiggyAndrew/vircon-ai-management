using HkSzBim.Domain.Enums;

namespace HkSzBim.Domain.Entities;

public class Project
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public ProjectStatus Status { get; set; } = ProjectStatus.准备;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? BoundaryJson { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
