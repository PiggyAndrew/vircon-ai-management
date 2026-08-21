using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Application.Services;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace HkSzBim.Infrastructure.Services;

/// <summary>双层权限服务：项目角色 / 全局角色 / 用户-全局角色绑定（对齐 OpenProject Membership + 全局角色）。</summary>
public class RoleService : IRoleService
{
    private readonly IRoleRepository _roles;
    private readonly ILogger<RoleService> _logger;

    public RoleService(IRoleRepository roles, ILogger<RoleService> logger)
    {
        _roles = roles;
        _logger = logger;
    }

    // ---------- 项目角色 ----------

    public async Task<IReadOnlyList<RoleDto>> ListRolesAsync(CancellationToken ct = default)
    {
        var roles = await _roles.GetProjectRolesAsync(ct);
        return roles.Select(ToDto).ToList();
    }

    public async Task<RoleDto> CreateRoleAsync(SaveRoleRequest request, CancellationToken ct = default)
    {
        Validate(request, ProjectPermissions.All);
        var entity = new Role
        {
            Name = request.Name.Trim(),
            Description = request.Description,
            PermissionKeys = Normalize(request.Permissions),
            IsBuiltin = false
        };
        await _roles.AddProjectRoleAsync(entity, ct);
        return ToDto(entity);
    }

    public async Task<RoleDto> UpdateRoleAsync(int id, SaveRoleRequest request, CancellationToken ct = default)
    {
        var role = await _roles.GetProjectRoleAsync(id, ct);
        if (role is null)
            throw new BusinessException(404, "项目角色不存在");
        Validate(request, ProjectPermissions.All);

        role.Name = request.Name.Trim();
        role.Description = request.Description;
        role.PermissionKeys = Normalize(request.Permissions);
        await _roles.UpdateProjectRoleAsync(role, ct);
        return ToDto(role);
    }

    public async Task DeleteRoleAsync(int id, CancellationToken ct = default)
    {
        var role = await _roles.GetProjectRoleAsync(id, ct);
        if (role is null)
            throw new BusinessException(404, "项目角色不存在");
        if (role.IsBuiltin)
            throw new BusinessException(400, "内置项目角色不可删除");
        await _roles.DeleteProjectRoleAsync(role, ct);
    }

    // ---------- 全局角色 ----------

    public async Task<IReadOnlyList<GlobalRoleDto>> ListGlobalRolesAsync(CancellationToken ct = default)
    {
        var roles = await _roles.GetGlobalRolesAsync(ct);
        return roles.Select(ToGlobalDto).ToList();
    }

    public async Task<GlobalRoleDto> CreateGlobalRoleAsync(SaveGlobalRoleRequest request, CancellationToken ct = default)
    {
        Validate(request, GlobalPermissions.All);
        var entity = new GlobalRole
        {
            Name = request.Name.Trim(),
            Description = request.Description,
            PermissionKeys = Normalize(request.Permissions),
            IsBuiltin = false
        };
        await _roles.AddGlobalRoleAsync(entity, ct);
        return ToGlobalDto(entity);
    }

    public async Task<GlobalRoleDto> UpdateGlobalRoleAsync(int id, SaveGlobalRoleRequest request, CancellationToken ct = default)
    {
        var role = await _roles.GetGlobalRoleAsync(id, ct);
        if (role is null)
            throw new BusinessException(404, "全局角色不存在");
        Validate(request, GlobalPermissions.All);

        role.Name = request.Name.Trim();
        role.Description = request.Description;
        role.PermissionKeys = Normalize(request.Permissions);
        await _roles.UpdateGlobalRoleAsync(role, ct);
        return ToGlobalDto(role);
    }

    public async Task DeleteGlobalRoleAsync(int id, CancellationToken ct = default)
    {
        var role = await _roles.GetGlobalRoleAsync(id, ct);
        if (role is null)
            throw new BusinessException(404, "全局角色不存在");
        if (role.IsBuiltin)
            throw new BusinessException(400, "内置全局角色不可删除");
        await _roles.DeleteGlobalRoleAsync(role, ct);
    }

    // ---------- 用户 → 全局角色绑定 ----------

    public async Task<IReadOnlyList<UserGlobalRoleDto>> ListUserGlobalRolesAsync(CancellationToken ct = default)
    {
        var bindings = await _roles.GetUserGlobalRolesAsync(ct);
        return bindings.Select(b => new UserGlobalRoleDto { UserId = b.UserId, GlobalRoleIds = b.GlobalRoleIds.ToList() }).ToList();
    }

    public async Task<IReadOnlyList<int>> GetUserGlobalRolesAsync(Guid userId, CancellationToken ct = default)
    {
        var binding = await _roles.GetUserGlobalRoleAsync(userId, ct);
        return binding?.GlobalRoleIds.ToList() ?? new List<int>();
    }

    public async Task<UserGlobalRoleDto> SetUserGlobalRolesAsync(Guid userId, SetUserGlobalRolesRequest request, CancellationToken ct = default)
    {
        var knownIds = (await _roles.GetGlobalRolesAsync(ct)).Select(r => r.Id).ToHashSet();
        foreach (var id in request.GlobalRoleIds)
        {
            if (!knownIds.Contains(id))
                throw new BusinessException(400, $"全局角色 {id} 不存在");
        }

        var binding = await _roles.GetUserGlobalRoleAsync(userId, ct);
        if (binding is null)
        {
            binding = new UserGlobalRole { UserId = userId, GlobalRoleIds = request.GlobalRoleIds.ToList() };
            await _roles.AddUserGlobalRoleAsync(binding, ct);
        }
        else
        {
            binding.GlobalRoleIds = request.GlobalRoleIds.ToList();
            await _roles.UpdateUserGlobalRoleAsync(binding, ct);
        }

        _logger.LogInformation("用户 {UserId} 全局角色绑定更新为 [{Roles}]", userId, string.Join(",", binding.GlobalRoleIds));
        return new UserGlobalRoleDto { UserId = binding.UserId, GlobalRoleIds = binding.GlobalRoleIds.ToList() };
    }

    // ---------- 权限点清单 ----------

    public Task<IReadOnlyList<PermissionDefDto>> ListProjectPermissionDefsAsync(CancellationToken ct = default)
    {
        IReadOnlyList<PermissionDefDto> defs = ProjectPermissionDefs
            .Select(p => new PermissionDefDto { Key = p.Key, Name = p.Name, Group = p.Group })
            .ToList();
        return Task.FromResult(defs);
    }

    public Task<IReadOnlyList<PermissionDefDto>> ListGlobalPermissionDefsAsync(CancellationToken ct = default)
    {
        IReadOnlyList<PermissionDefDto> defs = GlobalPermissionDefs
            .Select(p => new PermissionDefDto { Key = p.Key, Name = p.Name })
            .ToList();
        return Task.FromResult(defs);
    }

    // ---------- 校验与映射 ----------

    private static void Validate(SaveRoleRequest request, IReadOnlyCollection<string> allowed)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new BusinessException(400, "角色名称不能为空");
        ValidatePermissionKeys(request.Permissions, allowed);
    }

    private static void Validate(SaveGlobalRoleRequest request, IReadOnlyCollection<string> allowed)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new BusinessException(400, "角色名称不能为空");
        ValidatePermissionKeys(request.Permissions, allowed);
    }

    private static void ValidatePermissionKeys(IEnumerable<string> permissions, IReadOnlyCollection<string> allowed)
    {
        foreach (var key in permissions)
        {
            if (!allowed.Contains(key))
                throw new BusinessException(400, $"未知权限点：{key}");
        }
    }

    private static List<string> Normalize(IEnumerable<string> permissions) =>
        permissions.Distinct().OrderBy(p => p).ToList();

    private static RoleDto ToDto(Role r) => new()
    {
        Id = r.Id, Name = r.Name, Description = r.Description,
        Permissions = r.PermissionKeys.ToList(), IsBuiltin = r.IsBuiltin, BuiltinKind = r.BuiltinKind
    };

    private static GlobalRoleDto ToGlobalDto(GlobalRole r) => new()
    {
        Id = r.Id, Name = r.Name, Description = r.Description,
        Permissions = r.PermissionKeys.ToList(), IsBuiltin = r.IsBuiltin, BuiltinKind = r.BuiltinKind
    };

    private static readonly (string Key, string Name, string Group)[] ProjectPermissionDefs =
    {
        (ProjectPermissions.ViewProject, "查看项目", "项目"),
        (ProjectPermissions.SearchProject, "搜索项目", "项目"),
        (ProjectPermissions.EditProject, "编辑项目", "项目"),
        (ProjectPermissions.AddSubprojects, "添加子项目", "项目"),
        (ProjectPermissions.CopyProjects, "复制项目", "项目"),
        (ProjectPermissions.ArchiveProject, "归档项目", "项目"),
        (ProjectPermissions.ManageMembers, "管理成员", "项目"),
        (ProjectPermissions.ViewMembers, "查看成员", "项目"),
        (ProjectPermissions.InviteMembersByEmail, "邮箱邀请成员", "项目"),
        (ProjectPermissions.ManageVersions, "管理版本", "项目"),
        (ProjectPermissions.ManageTypes, "管理工作包类型", "项目"),
        (ProjectPermissions.ManageCategories, "管理类别", "项目"),
        (ProjectPermissions.SelectProjectModules, "选择项目模块", "项目"),
        (ProjectPermissions.ViewProjectAttributes, "查看项目属性", "项目"),
        (ProjectPermissions.EditProjectAttributes, "编辑项目属性", "项目"),
        (ProjectPermissions.ViewWorkPackages, "查看工作包", "工作包"),
        (ProjectPermissions.AddWorkPackages, "创建工作包", "工作包"),
        (ProjectPermissions.EditWorkPackages, "编辑工作包", "工作包"),
        (ProjectPermissions.DeleteWorkPackages, "删除工作包", "工作包"),
        (ProjectPermissions.ChangeWorkPackageStatus, "变更状态", "工作包"),
        (ProjectPermissions.AssignVersions, "分配版本", "工作包"),
        (ProjectPermissions.ManageWorkPackageRelations, "管理工作包关系", "工作包"),
        (ProjectPermissions.ManageSubtasks, "管理子任务", "工作包"),
        (ProjectPermissions.AddWorkPackageComments, "添加评论", "工作包"),
        (ProjectPermissions.EditWorkPackageComments, "编辑评论", "工作包"),
        (ProjectPermissions.EditOwnWorkPackageComments, "编辑自己的评论", "工作包"),
        (ProjectPermissions.AddWorkPackageAttachments, "添加附件", "工作包"),
        (ProjectPermissions.ViewWorkPackageWatchers, "查看关注者", "工作包"),
        (ProjectPermissions.AddWorkPackageWatchers, "添加关注者", "工作包"),
        (ProjectPermissions.DeleteWorkPackageWatchers, "删除关注者", "工作包"),
        (ProjectPermissions.ExportWorkPackages, "导出工作包", "工作包"),
        (ProjectPermissions.CopyWorkPackages, "复制工作包", "工作包"),
        (ProjectPermissions.MoveWorkPackages, "移动工作包", "工作包"),
        (ProjectPermissions.LogTime, "记工时", "时间追踪"),
        (ProjectPermissions.ViewTimeEntries, "查看工时", "时间追踪"),
        (ProjectPermissions.ViewWikiPages, "查看 Wiki", "Wiki"),
        (ProjectPermissions.EditWikiPages, "编辑 Wiki", "Wiki"),
        (ProjectPermissions.ManageWiki, "管理 Wiki", "Wiki"),
        (ProjectPermissions.ViewDocuments, "查看文档", "文档"),
        (ProjectPermissions.ManageDocuments, "管理文档", "文档")
    };

    private static readonly (string Key, string Name)[] GlobalPermissionDefs =
    {
        (GlobalPermissions.AddProject, "创建项目"),
        (GlobalPermissions.CreateUser, "创建用户"),
        (GlobalPermissions.ManageUser, "管理用户"),
        (GlobalPermissions.ViewUserEmail, "查看用户邮箱"),
        (GlobalPermissions.ManagePlaceholderUser, "管理占位用户"),
        (GlobalPermissions.ManagePublicProjectQueries, "管理公共项目查询"),
        (GlobalPermissions.ManageRoles, "管理角色")
    };
}