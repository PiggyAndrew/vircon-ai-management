namespace HkSzBim.Domain.Entities;

/// <summary>工作包关注者（复合主键 WorkPackageId + UserId）。</summary>
public class Watcher
{
    public int WorkPackageId { get; set; }
    public Guid UserId { get; set; }
}