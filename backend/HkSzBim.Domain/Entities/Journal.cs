namespace HkSzBim.Domain.Entities;

/// <summary>
/// 变更历史 + 评论（活动流/通知基础）。
/// action 取值 create / update / status / assign / comment / time。
/// </summary>
public class Journal
{
    public int Id { get; set; }
    public int WorkPackageId { get; set; }
    public Guid? UserId { get; set; }
    public string Action { get; set; } = "update";
    public string? Details { get; set; }
    /// <summary>评论正文（action == comment 时）。</summary>
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}