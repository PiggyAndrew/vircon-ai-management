namespace HkSzBim.Domain.Entities;

/// <summary>项目成员 + 角色（项目级权限，对齐 OpenProject Membership；一个成员可绑定多个项目角色）。</summary>
public class ProjectMember
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Guid UserId { get; set; }
    public List<int> RoleIds { get; set; } = new();
}