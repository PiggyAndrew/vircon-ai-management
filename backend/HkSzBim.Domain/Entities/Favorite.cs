namespace HkSzBim.Domain.Entities;

/// <summary>
/// 收藏关系（对齐 OpenProject Favorite，user_id + project_id 唯一）。
/// </summary>
public class Favorite
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public int ProjectId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
