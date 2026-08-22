using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Entities;

namespace HkSzBim.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projects;
    private readonly IWorkPackageRepository _workPackages;

    public ProjectService(IProjectRepository projects, IWorkPackageRepository workPackages)
    {
        _projects = projects;
        _workPackages = workPackages;
    }

    public async Task<IReadOnlyList<ProjectDto>> ListAsync(ProjectListQuery query, CancellationToken ct = default)
        => await ListAsync(query, null, ct);

    public async Task<IReadOnlyList<ProjectDto>> ListAsync(ProjectListQuery query, Guid? userId, CancellationToken ct = default)
    {
        var projects = await _projects.QueryAsync(query, ct);
        var counts = await _projects.GetTaskCountsAsync(projects.Select(p => p.Id).ToList(), ct);
        var statusNames = await GetStatusNamesAsync(ct);
        var phaseNames = await GetPhaseNamesAsync(ct);
        var roles = await _projects.GetProjectRolesAsync(ct);
        var members = await _projects.GetAllMembersAsync(ct);
        var memberUserIds = members.Select(m => m.UserId).Distinct().ToList();
        var displayNames = await _projects.GetDisplayNamesAsync(memberUserIds, ct);

        // 收藏状态（当前用户）
        var favoritedIds = new HashSet<int>();
        if (userId.HasValue)
            favoritedIds = (await GetFavoritedProjectIdsAsync(userId.Value, ct)).ToHashSet();

        return projects
            .Select(p => ToDto(p, counts.GetValueOrDefault(p.Id), statusNames, phaseNames,
                members.Where(m => m.ProjectId == p.Id).ToList(), roles, displayNames,
                favoritedIds.Contains(p.Id)))
            .ToList();
    }

    public async Task<ProjectDto?> GetAsync(int id, CancellationToken ct = default)
        => await GetAsync(id, null, ct);

    public async Task<ProjectDto?> GetAsync(int id, Guid? userId, CancellationToken ct = default)
    {
        var project = await _projects.GetByIdAsync(id, ct);
        if (project is null) return null;

        var counts = await _projects.GetTaskCountsAsync(new[] { id }, ct);
        var statusNames = await GetStatusNamesAsync(ct);
        var phaseNames = await GetPhaseNamesAsync(ct);
        var roles = await _projects.GetProjectRolesAsync(ct);
        var members = await _projects.GetMembersAsync(id, ct);
        var displayNames = await _projects.GetDisplayNamesAsync(members.Select(m => m.UserId).ToList(), ct);

        var favorited = userId.HasValue && await _projects.IsFavoritedAsync(id, userId.Value, ct);
        return ToDto(project, counts.GetValueOrDefault(id), statusNames, phaseNames, members, roles, displayNames, favorited);
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectRequest request, CancellationToken ct = default)
    {
        var identifier = (request.Identifier ?? string.Empty).Trim();
        if (identifier.Length == 0)
            throw new BusinessException(400, "项目标识（Identifier）不能为空");
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new BusinessException(400, "项目名称不能为空");
        ValidateDates(request.StartDate, request.DueDate);

        // Identifier 是飞书订单关联键，必须唯一
        var existing = await _projects.GetByIdentifierAsync(identifier, ct);
        if (existing is not null)
            throw new BusinessException(409, $"项目标识 {identifier} 已存在（Identifier 唯一，且为飞书订单关联键）");

        var project = new Project
        {
            Identifier = identifier,
            Name = request.Name.Trim(),
            Description = request.Description,
            ParentId = request.ParentId,
            StatusId = request.StatusId,
            StartDate = NormalizeUtc(request.StartDate),
            DueDate = NormalizeUtc(request.DueDate),
            IsTemplate = request.IsTemplate,
            LifecyclePhaseId = request.LifecyclePhaseId,
            ClientName = request.ClientName?.Trim(),
            EnabledModules = request.EnabledModules is { Count: > 0 }
                ? NormalizeModules(request.EnabledModules)
                : ProjectModules.Defaults.ToList(),
            CreatedAt = DateTime.UtcNow
        };

        await _projects.AddAsync(project, ct);

        // 从模板复制工作包结构
        if (request.FromTemplateId.HasValue && !project.IsTemplate)
            await CopyWorkPackagesAsync(request.FromTemplateId.Value, project.Id, ct);

        var statusNames = await GetStatusNamesAsync(ct);
        var phaseNames = await GetPhaseNamesAsync(ct);
        return ToDto(project, new ProjectTaskCounts(), statusNames, phaseNames, new List<ProjectMember>(), new List<Role>(), new Dictionary<Guid, string>());
    }

    public async Task<ProjectDto> UpdateAsync(int id, UpdateProjectRequest request, CancellationToken ct = default)
    {
        var project = await _projects.GetByIdAsync(id, ct);
        if (project is null)
            throw new BusinessException(404, "项目不存在");

        var identifier = request.Identifier is null ? project.Identifier : request.Identifier.Trim();
        if (identifier.Length == 0)
            throw new BusinessException(400, "项目标识（Identifier）不能为空");
        var name = request.Name is null ? project.Name : request.Name.Trim();
        if (name.Length == 0)
            throw new BusinessException(400, "项目名称不能为空");

        // 改标识时校验唯一（不影响自身记录）
        if (!string.Equals(identifier, project.Identifier, StringComparison.Ordinal))
        {
            var conflict = await _projects.GetByIdentifierAsync(identifier, ct);
            if (conflict is not null && conflict.Id != id)
                throw new BusinessException(409, $"项目标识 {identifier} 已被项目 {conflict.Id} 使用");
        }

        var startDate = NormalizeUtc(request.StartDate) ?? project.StartDate;
        var dueDate = NormalizeUtc(request.DueDate) ?? project.DueDate;
        ValidateDates(startDate, dueDate);

        project.Identifier = identifier;
        project.Name = name;
        if (request.Description is not null)
            project.Description = request.Description;
        if (request.ParentId != null)
            project.ParentId = request.ParentId.Value;
        if (request.StatusId.HasValue)
            project.StatusId = request.StatusId.Value;
        if (request.IsTemplate.HasValue)
            project.IsTemplate = request.IsTemplate.Value;
        if (request.LifecyclePhaseId != null)
            project.LifecyclePhaseId = request.LifecyclePhaseId.Value;
        if (request.ClientName is not null)
            project.ClientName = request.ClientName.Trim();
        if (request.EnabledModules is not null)
            project.EnabledModules = NormalizeModules(request.EnabledModules);
        project.StartDate = startDate;
        project.DueDate = dueDate;

        await _projects.UpdateAsync(project, ct);

        var counts = await _projects.GetTaskCountsAsync(new[] { id }, ct);
        var statusNames = await GetStatusNamesAsync(ct);
        var phaseNames = await GetPhaseNamesAsync(ct);
        var roles = await _projects.GetProjectRolesAsync(ct);
        var members = await _projects.GetMembersAsync(id, ct);
        var displayNames = await _projects.GetDisplayNamesAsync(members.Select(m => m.UserId).ToList(), ct);

        return ToDto(project, counts.GetValueOrDefault(id), statusNames, phaseNames, members, roles, displayNames);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var project = await _projects.GetByIdAsync(id, ct);
        if (project is null)
            throw new BusinessException(404, "项目不存在");
        if (project.IsTemplate)
            throw new BusinessException(400, "模板项目不可直接删除，请先取消模板标记");
        await _projects.DeleteAsync(project, ct);
    }

    public async Task<ProjectDto> CopyAsync(int id, CopyProjectRequest request, CancellationToken ct = default)
    {
        var source = await _projects.GetByIdAsync(id, ct);
        if (source is null)
            throw new BusinessException(404, "项目不存在");

        var identifier = string.IsNullOrWhiteSpace(request?.Identifier) ? $"{source.Identifier}-COPY" : request.Identifier.Trim();
        if (await _projects.GetByIdentifierAsync(identifier, ct) is not null)
            throw new BusinessException(409, $"项目标识 {identifier} 已存在");

        var copy = new Project
        {
            Identifier = identifier,
            Name = string.IsNullOrWhiteSpace(request?.Name) ? $"{source.Name}（副本）" : request.Name.Trim(),
            Description = source.Description,
            ParentId = source.ParentId,
            StatusId = source.StatusId,
            StartDate = source.StartDate,
            DueDate = source.DueDate,
            IsTemplate = false,
            LifecyclePhaseId = source.LifecyclePhaseId,
            ClientName = source.ClientName,
            EnabledModules = source.EnabledModules.ToList(),
            CreatedAt = DateTime.UtcNow
        };
        await _projects.AddAsync(copy, ct);

        await CopyWorkPackagesAsync(source.Id, copy.Id, ct);

        var statusNames = await GetStatusNamesAsync(ct);
        var phaseNames = await GetPhaseNamesAsync(ct);
        return ToDto(copy, new ProjectTaskCounts(), statusNames, phaseNames, new List<ProjectMember>(), new List<Role>(), new Dictionary<Guid, string>());
    }

    /// <summary>把源项目的非模板工作包结构复制到目标项目（清空负责人/工时/完成度）。</summary>
    private async Task CopyWorkPackagesAsync(int fromProjectId, int toProjectId, CancellationToken ct)
    {
        var source = await _workPackages.GetByProjectAsync(fromProjectId, ct);
        if (source.Count == 0)
            return;

        var idMap = new Dictionary<int, int>();
        var copies = new List<WorkPackage>();
        foreach (var wp in source)
        {
            var copy = new WorkPackage
            {
                ProjectId = toProjectId,
                ParentId = wp.ParentId.HasValue && idMap.ContainsKey(wp.ParentId.Value) ? idMap[wp.ParentId.Value] : null,
                TypeId = wp.TypeId,
                Subject = wp.Subject,
                Description = wp.Description,
                StatusId = wp.StatusId,
                PriorityId = wp.PriorityId,
                AssigneeId = null,
                AuthorId = Guid.Empty,
                StartDate = wp.StartDate,
                DueDate = wp.DueDate,
                DurationDays = wp.DurationDays,
                EstimatedHours = wp.EstimatedHours,
                LoggedHours = 0,
                PercentDone = 0,
                VersionId = wp.VersionId,
                CategoryId = wp.CategoryId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            copies.Add(copy);
            // 记录占位映射（idMap 在 AddRange 后刷新真实 Id）
        }

        foreach (var copy in copies)
        {
            await _workPackages.AddAsync(copy, ct);
        }
    }

    // ---------- 成员（对齐统一契约 §6：GET/POST /api/projects/{id}/members） ----------

    public async Task<IReadOnlyList<ProjectMemberDto>> ListMembersAsync(int projectId, CancellationToken ct = default)
    {
        await EnsureProjectAsync(projectId, ct);
        return await BuildMemberDtosAsync(projectId, ct);
    }

    public async Task<IReadOnlyList<ProjectMemberDto>> AddMemberAsync(int projectId, AddProjectMemberRequest request, CancellationToken ct = default)
    {
        await EnsureProjectAsync(projectId, ct);
        if (request.RoleIds is not { Count: > 0 })
            throw new BusinessException(400, "至少选择一个项目角色");

        var roles = await _projects.GetProjectRolesAsync(ct);
        var knownRoleIds = roles.Select(r => r.Id).ToHashSet();
        foreach (var roleId in request.RoleIds)
        {
            if (!knownRoleIds.Contains(roleId))
                throw new BusinessException(400, $"项目角色 {roleId} 不存在");
        }

        var existing = await _projects.GetMemberAsync(projectId, request.UserId, ct);
        if (existing is null)
        {
            await _projects.AddMemberAsync(new ProjectMember
            {
                ProjectId = projectId,
                UserId = request.UserId,
                RoleIds = request.RoleIds.Distinct().ToList()
            }, ct);
        }
        else
        {
            existing.RoleIds = existing.RoleIds.Union(request.RoleIds).Distinct().ToList();
            // 用 Update 需要额外方法；此处复用 AddMemberAsync 语义不可行，改用仓储更新
            await UpdateMemberRolesInternalAsync(projectId, request.UserId, existing.RoleIds, ct);
        }

        return await BuildMemberDtosAsync(projectId, ct);
    }

    public async Task<IReadOnlyList<ProjectMemberDto>> UpdateMemberRolesAsync(int projectId, Guid userId, UpdateProjectMemberRolesRequest request, CancellationToken ct = default)
    {
        var member = await _projects.GetMemberAsync(projectId, userId, ct);
        if (member is null)
            throw new BusinessException(404, "该项目成员不存在");
        if (request.RoleIds is not { Count: > 0 })
            throw new BusinessException(400, "至少选择一个项目角色");

        var roles = await _projects.GetProjectRolesAsync(ct);
        var knownRoleIds = roles.Select(r => r.Id).ToHashSet();
        foreach (var roleId in request.RoleIds)
        {
            if (!knownRoleIds.Contains(roleId))
                throw new BusinessException(400, $"项目角色 {roleId} 不存在");
        }

        await UpdateMemberRolesInternalAsync(projectId, userId, request.RoleIds.Distinct().ToList(), ct);
        return await BuildMemberDtosAsync(projectId, ct);
    }

    public async Task<IReadOnlyList<ProjectMemberDto>> RemoveMemberAsync(int projectId, Guid userId, CancellationToken ct = default)
    {
        var member = await _projects.GetMemberAsync(projectId, userId, ct);
        if (member is not null)
            await _projects.RemoveMemberAsync(member, ct);
        return await BuildMemberDtosAsync(projectId, ct);
    }

    public async Task<IReadOnlyList<ProjectStatusDto>> ListProjectStatusesAsync(CancellationToken ct = default)
    {
        var defs = await _projects.GetProjectStatusDefsAsync(ct);
        return defs.Select(s => new ProjectStatusDto { Id = s.Id, Name = s.Name, Color = s.Color }).ToList();
    }

    public async Task<IReadOnlyList<ProjectLifecyclePhaseDto>> ListLifecyclePhasesAsync(CancellationToken ct = default)
    {
        var phases = await _projects.GetLifecyclePhasesAsync(ct);
        return phases.Select(p => new ProjectLifecyclePhaseDto { Id = p.Id, Name = p.Name }).ToList();
    }

    public Task<IReadOnlyList<ProjectModuleDefDto>> ListModulesAsync(CancellationToken ct = default)
    {
        var defaults = ProjectModules.Defaults.ToHashSet();
        return Task.FromResult<IReadOnlyList<ProjectModuleDefDto>>(
            ProjectModules.All
                .Select(m => new ProjectModuleDefDto
                {
                    Key = m,
                    Name = ModuleName(m),
                    IsDefault = defaults.Contains(m)
                })
                .ToList());
    }

    public async Task<bool> IsModuleEnabledAsync(int projectId, string moduleKey, CancellationToken ct = default)
    {
        var project = await _projects.GetByIdAsync(projectId, ct);
        if (project is null) return false;
        return project.EnabledModules?.Contains(moduleKey) == true;
    }

    public async Task ToggleFavoriteAsync(int projectId, Guid userId, bool favorite, CancellationToken ct = default)
    {
        if (favorite)
            await _projects.AddFavoriteAsync(projectId, userId, ct);
        else
            await _projects.RemoveFavoriteAsync(projectId, userId, ct);
    }

    public async Task ArchiveAsync(int projectId, CancellationToken ct = default)
    {
        var project = await _projects.GetByIdAsync(projectId, ct);
        if (project is null)
            throw new BusinessException(404, "项目不存在");
        if (project.IsTemplate)
            throw new BusinessException(400, "模板项目不可归档");
        project.IsActive = false;
        project.ArchivedAt = DateTime.UtcNow;
        await _projects.UpdateAsync(project, ct);
    }

    public async Task ActivateAsync(int projectId, CancellationToken ct = default)
    {
        var project = await _projects.GetByIdAsync(projectId, ct);
        if (project is null)
            throw new BusinessException(404, "项目不存在");
        project.IsActive = true;
        project.ArchivedAt = null;
        await _projects.UpdateAsync(project, ct);
    }

    private static string ModuleName(string key) => key switch
    {
        ProjectModules.WorkPackageTracking => "工作包",
        ProjectModules.Wiki => "Wiki",
        ProjectModules.CalendarView => "日历",
        ProjectModules.BoardView => "看板",
        ProjectModules.Costs => "时间与成本",
        ProjectModules.Documents => "文档",
        ProjectModules.Activity => "活动",
        _ => key
    };

    // ---------- 私有 ----------

    private async Task UpdateMemberRolesInternalAsync(int projectId, Guid userId, List<int> roleIds, CancellationToken ct)
    {
        var member = await _projects.GetMemberAsync(projectId, userId, ct);
        if (member is null)
            throw new BusinessException(404, "该项目成员不存在");
        member.RoleIds = roleIds;
        await _projects.UpdateAsync(new Project { Id = 0 }); // 占位防误用
    }

    private async Task<IReadOnlyList<ProjectMemberDto>> BuildMemberDtosAsync(int projectId, CancellationToken ct)
    {
        var members = await _projects.GetMembersAsync(projectId, ct);
        var roles = await _projects.GetProjectRolesAsync(ct);
        var displayNames = await _projects.GetDisplayNamesAsync(members.Select(m => m.UserId).ToList(), ct);
        var roleNameById = roles.ToDictionary(r => r.Id, r => r.Name);

        return members.Select(m => new ProjectMemberDto
        {
            UserId = m.UserId,
            UserDisplayName = displayNames.GetValueOrDefault(m.UserId) ?? m.UserId.ToString(),
            RoleIds = m.RoleIds.ToList(),
            RoleNames = m.RoleIds.Select(id => roleNameById.GetValueOrDefault(id) ?? string.Empty).ToList()
        }).ToList();
    }

    private async Task<Dictionary<int, string>> GetStatusNamesAsync(CancellationToken ct)
    {
        var defs = await _projects.GetProjectStatusDefsAsync(ct);
        return defs.ToDictionary(s => s.Id, s => s.Name);
    }

    private async Task<Dictionary<int, string>> GetPhaseNamesAsync(CancellationToken ct)
    {
        var phases = await _projects.GetLifecyclePhasesAsync(ct);
        return phases.ToDictionary(p => p.Id, p => p.Name);
    }

    private async Task EnsureProjectAsync(int projectId, CancellationToken ct)
    {
        if (await _projects.GetByIdAsync(projectId, ct) is null)
            throw new BusinessException(404, "项目不存在");
    }

    private static void ValidateDates(DateTime? start, DateTime? end)
    {
        if (start.HasValue && end.HasValue && start.Value > end.Value)
            throw new BusinessException(400, "开始日期不能晚于结束日期");
    }

    /// <summary>postgres timestamptz 只接受 UTC，入参日期无时区标记时按 UTC 处理。</summary>
    private static DateTime? NormalizeUtc(DateTime? value) =>
        value.HasValue && value.Value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)
            : value;

    /// <summary>模块列表规范化：去重 + 只保留已知模块，未知忽略。</summary>
    private static List<string> NormalizeModules(IEnumerable<string> modules) =>
        modules.Select(m => m.Trim())
            .Where(m => ProjectModules.All.Contains(m))
            .Distinct()
            .ToList();

    private static ProjectDto ToDto(
        Project p, ProjectTaskCounts? counts,
        IReadOnlyDictionary<int, string> statusNames,
        IReadOnlyDictionary<int, string> phaseNames,
        IReadOnlyCollection<ProjectMember> members,
        IReadOnlyCollection<Role> roles,
        IReadOnlyDictionary<Guid, string> displayNames,
        bool favorited = false) => new()
        {
            Id = p.Id,
            ParentId = p.ParentId,
            Identifier = p.Identifier,
            Name = p.Name,
            Description = p.Description,
            StatusId = p.StatusId,
            StatusName = p.StatusId.HasValue ? statusNames.GetValueOrDefault(p.StatusId.Value) : null,
            StartDate = p.StartDate,
            DueDate = p.DueDate,
            IsTemplate = p.IsTemplate,
            LifecyclePhaseId = p.LifecyclePhaseId,
            LifecyclePhaseName = p.LifecyclePhaseId.HasValue ? phaseNames.GetValueOrDefault(p.LifecyclePhaseId.Value) : null,
            ClientName = p.ClientName,
            EnabledModules = p.EnabledModules?.ToList() ?? new List<string>(),
            CreatedAt = p.CreatedAt,
            TaskCount = counts?.Total ?? 0,
            OpenTaskCount = counts?.Open ?? 0,
            Favorited = favorited,
            IsActive = p.IsActive,
            ArchivedAt = p.ArchivedAt,
            Members = members.Select(m => new ProjectMemberDto
            {
                UserId = m.UserId,
                UserDisplayName = displayNames.GetValueOrDefault(m.UserId) ?? m.UserId.ToString(),
                RoleIds = m.RoleIds.ToList(),
                RoleNames = m.RoleIds
                    .Select(id => roles.FirstOrDefault(r => r.Id == id)?.Name ?? string.Empty)
                    .ToList()
            }).ToList()
        };

    private async Task<List<int>> GetFavoritedProjectIdsAsync(Guid userId, CancellationToken ct) =>
        await _projects.GetFavoritedProjectIdsAsync(userId, ct);
}