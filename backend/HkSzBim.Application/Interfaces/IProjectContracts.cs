using HkSzBim.Application.DTOs;
using HkSzBim.Domain.Entities;

namespace HkSzBim.Application.Interfaces;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> ListAsync(ProjectListQuery query, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectDto>> ListAsync(ProjectListQuery query, Guid? userId, CancellationToken ct = default);
    Task<ProjectDto?> GetAsync(int id, CancellationToken ct = default);
    Task<ProjectDto?> GetAsync(int id, Guid? userId, CancellationToken ct = default);
    Task<ProjectDto> CreateAsync(CreateProjectRequest request, CancellationToken ct = default);
    Task<ProjectDto> UpdateAsync(int id, UpdateProjectRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<ProjectDto> CopyAsync(int id, CopyProjectRequest request, CancellationToken ct = default);

    // 成员（对齐统一契约 §6：GET/POST /api/projects/{id}/members）
    Task<IReadOnlyList<ProjectMemberDto>> ListMembersAsync(int projectId, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectMemberDto>> AddMemberAsync(int projectId, AddProjectMemberRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectMemberDto>> UpdateMemberRolesAsync(int projectId, Guid userId, UpdateProjectMemberRolesRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectMemberDto>> RemoveMemberAsync(int projectId, Guid userId, CancellationToken ct = default);

    // 配置
    Task<IReadOnlyList<ProjectStatusDto>> ListProjectStatusesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ProjectLifecyclePhaseDto>> ListLifecyclePhasesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ProjectModuleDefDto>> ListModulesAsync(CancellationToken ct = default);
    Task<bool> IsModuleEnabledAsync(int projectId, string moduleKey, CancellationToken ct = default);
    Task ToggleFavoriteAsync(int projectId, Guid userId, bool favorite, CancellationToken ct = default);
    Task ArchiveAsync(int projectId, CancellationToken ct = default);
    Task ActivateAsync(int projectId, CancellationToken ct = default);
}

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Project?> GetByIdentifierAsync(string identifier, CancellationToken ct = default);
    Task<IReadOnlyList<Project>> QueryAsync(ProjectListQuery query, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, ProjectTaskCounts>> GetTaskCountsAsync(
        IReadOnlyCollection<int> projectIds, CancellationToken ct = default);
    Task AddAsync(Project project, CancellationToken ct = default);
    Task UpdateAsync(Project project, CancellationToken ct = default);
    Task DeleteAsync(Project project, CancellationToken ct = default);

    // 成员
    Task<IReadOnlyList<ProjectMember>> GetMembersAsync(int projectId, CancellationToken ct = default);
    Task<ProjectMember?> GetMemberAsync(int projectId, Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectMember>> GetAllMembersAsync(CancellationToken ct = default);
    Task AddMemberAsync(ProjectMember member, CancellationToken ct = default);
    Task RemoveMemberAsync(ProjectMember member, CancellationToken ct = default);
    Task<IReadOnlyList<Role>> GetProjectRolesAsync(CancellationToken ct = default);

    // 项目状态 / 生命周期
    Task<IReadOnlyList<ProjectStatusDef>> GetProjectStatusDefsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ProjectLifecyclePhase>> GetLifecyclePhasesAsync(CancellationToken ct = default);

    // 用户显示名（成员 DTO 组装用）
    Task<IReadOnlyDictionary<Guid, string>> GetDisplayNamesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken ct = default);

    // 收藏
    Task<bool> IsFavoritedAsync(int projectId, Guid userId, CancellationToken ct = default);
    Task AddFavoriteAsync(int projectId, Guid userId, CancellationToken ct = default);
    Task RemoveFavoriteAsync(int projectId, Guid userId, CancellationToken ct = default);
    Task<List<int>> GetFavoritedProjectIdsAsync(Guid userId, CancellationToken ct = default);
}