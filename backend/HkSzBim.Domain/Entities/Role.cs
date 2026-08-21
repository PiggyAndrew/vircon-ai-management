namespace HkSzBim.Domain.Entities;

/// <summary>项目角色：在具体项目内生效，由项目角色持有，通过 ProjectMember（Membership）绑定到成员。</summary>
public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<string> PermissionKeys { get; set; } = new();
    public bool IsBuiltin { get; set; }
    /// <summary>内置角色类型：admin / member / reader。</summary>
    public string? BuiltinKind { get; set; }
}