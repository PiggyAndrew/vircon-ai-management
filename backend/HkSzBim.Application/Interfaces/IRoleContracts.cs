using HkSzBim.Application.DTOs;
using HkSzBim.Domain.Entities;

namespace HkSzBim.Application.Interfaces;

/// <summary>双层权限（全局角色 + 项目角色）与用户管理服务。</summary>
public interface IRoleService
{
    // 项目角色
    Task<IReadOnlyList<RoleDto>> ListRolesAsync(CancellationToken ct = default);
    Task<RoleDto> CreateRoleAsync(SaveRoleRequest request, CancellationToken ct = default);
    Task<RoleDto> UpdateRoleAsync(int id, SaveRoleRequest request, CancellationToken ct = default);
    Task DeleteRoleAsync(int id, CancellationToken ct = default);

    // 全局角色
    Task<IReadOnlyList<GlobalRoleDto>> ListGlobalRolesAsync(CancellationToken ct = default);
    Task<GlobalRoleDto> CreateGlobalRoleAsync(SaveGlobalRoleRequest request, CancellationToken ct = default);
    Task<GlobalRoleDto> UpdateGlobalRoleAsync(int id, SaveGlobalRoleRequest request, CancellationToken ct = default);
    Task DeleteGlobalRoleAsync(int id, CancellationToken ct = default);

    // 用户 → 全局角色绑定
    Task<IReadOnlyList<UserGlobalRoleDto>> ListUserGlobalRolesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<int>> GetUserGlobalRolesAsync(Guid userId, CancellationToken ct = default);
    Task<UserGlobalRoleDto> SetUserGlobalRolesAsync(Guid userId, SetUserGlobalRolesRequest request, CancellationToken ct = default);

    // 权限点清单（角色配置界面用）
    Task<IReadOnlyList<PermissionDefDto>> ListProjectPermissionDefsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<PermissionDefDto>> ListGlobalPermissionDefsAsync(CancellationToken ct = default);
}

public interface IUserAdminService
{
    Task<IReadOnlyList<UserAdminDto>> ListAsync(CancellationToken ct = default);
    Task<IReadOnlyList<AssignableUserDto>> ListAssignableAsync(CancellationToken ct = default);
    Task<UserAdminDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<UserAdminDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

/// <summary>AI 适配层服务（审计 AiAgentRun）。</summary>
public interface IAiAgentService
{
    Task<IReadOnlyList<AiAgentDefDto>> ListAgentsAsync(CancellationToken ct = default);
    Task<AiAgentRunDto> RunAsync(string agentName, RunAiAgentRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<AiAgentRunDto>> ListRunsAsync(CancellationToken ct = default);
    Task<AiAgentRunDto> ConfirmAsync(int id, string decision, Guid confirmedBy, CancellationToken ct = default);
}

public interface IRoleRepository
{
    Task<IReadOnlyList<Role>> GetProjectRolesAsync(CancellationToken ct = default);
    Task<Role?> GetProjectRoleAsync(int id, CancellationToken ct = default);
    Task AddProjectRoleAsync(Role role, CancellationToken ct = default);
    Task UpdateProjectRoleAsync(Role role, CancellationToken ct = default);
    Task DeleteProjectRoleAsync(Role role, CancellationToken ct = default);

    Task<IReadOnlyList<GlobalRole>> GetGlobalRolesAsync(CancellationToken ct = default);
    Task<GlobalRole?> GetGlobalRoleAsync(int id, CancellationToken ct = default);
    Task AddGlobalRoleAsync(GlobalRole role, CancellationToken ct = default);
    Task UpdateGlobalRoleAsync(GlobalRole role, CancellationToken ct = default);
    Task DeleteGlobalRoleAsync(GlobalRole role, CancellationToken ct = default);

    Task<IReadOnlyList<UserGlobalRole>> GetUserGlobalRolesAsync(CancellationToken ct = default);
    Task<UserGlobalRole?> GetUserGlobalRoleAsync(Guid userId, CancellationToken ct = default);
    Task AddUserGlobalRoleAsync(UserGlobalRole binding, CancellationToken ct = default);
    Task UpdateUserGlobalRoleAsync(UserGlobalRole binding, CancellationToken ct = default);
}

/// <summary>AI 运行审计存储。</summary>
public interface IAiRunRepository
{
    Task<IReadOnlyList<AiAgentRun>> ListRunsAsync(CancellationToken ct = default);
    Task<AiAgentRun?> GetAsync(int id, CancellationToken ct = default);
    Task AddAsync(AiAgentRun run, CancellationToken ct = default);
    Task UpdateAsync(AiAgentRun run, CancellationToken ct = default);
}