namespace HkSzBim.Domain.Entities;

/// <summary>用户 → 全局角色绑定（一个用户可绑定多个全局角色）。</summary>
public class UserGlobalRole
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public List<int> GlobalRoleIds { get; set; } = new();
}