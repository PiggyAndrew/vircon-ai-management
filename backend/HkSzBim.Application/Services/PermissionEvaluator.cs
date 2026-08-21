using HkSzBim.Domain.Entities;

namespace HkSzBim.Application.Services;

/// <summary>
/// 双层权限计算（对齐 OpenProject：全局权限 + 项目权限），纯函数、可单测。
/// 与前端 frontend/src/api/mock/permissions.ts 的 rolesToPermissions / globalRolesToPermissions 语义一致。
/// </summary>
public static class PermissionEvaluator
{
    /// <summary>项目角色 id 集合 → 项目权限键集合（并集）。</summary>
    public static HashSet<string> RolesToPermissions(
        IEnumerable<Role> roles, IReadOnlyCollection<int> roleIds)
    {
        var ids = new HashSet<int>(roleIds);
        var set = new HashSet<string>();
        foreach (var role in roles)
        {
            if (ids.Contains(role.Id))
                set.UnionWith(role.PermissionKeys);
        }
        return set;
    }

    /// <summary>全局角色 id 集合 → 全局权限键集合（并集）。</summary>
    public static HashSet<string> GlobalRolesToPermissions(
        IEnumerable<GlobalRole> roles, IReadOnlyCollection<int> globalRoleIds)
    {
        var ids = new HashSet<int>(globalRoleIds);
        var set = new HashSet<string>();
        foreach (var role in roles)
        {
            if (ids.Contains(role.Id))
                set.UnionWith(role.PermissionKeys);
        }
        return set;
    }

    public static bool HasPermission(IEnumerable<string> permissions, string key) =>
        permissions.Contains(key);
}