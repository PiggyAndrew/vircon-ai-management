namespace HkSzBim.Domain.Entities;

/// <summary>全局角色：不依赖具体项目，由全局角色持有，绑定到用户（管理级，对齐 OpenProject permissible_on: :global）。</summary>
public class GlobalRole
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<string> PermissionKeys { get; set; } = new();
    public bool IsBuiltin { get; set; }
    /// <summary>内置全局角色类型：company_admin。</summary>
    public string? BuiltinKind { get; set; }
}