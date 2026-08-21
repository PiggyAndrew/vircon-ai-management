namespace HkSzBim.Domain.Entities;

/// <summary>时间追踪（按工作包记工时，替代旧 Timesheet 体系）。</summary>
public class TimeEntry
{
    public int Id { get; set; }
    public int WorkPackageId { get; set; }
    public int ProjectId { get; set; }
    public Guid UserId { get; set; }
    public DateTime SpentOn { get; set; }
    public decimal Hours { get; set; }
    public int? ActivityId { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}