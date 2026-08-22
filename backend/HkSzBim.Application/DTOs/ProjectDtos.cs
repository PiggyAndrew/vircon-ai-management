namespace HkSzBim.Application.DTOs;

public class ProjectListQuery
{
    public int? StatusId { get; set; }
    public int? TeamId { get; set; }
    public bool? IsTemplate { get; set; }
    public string? Search { get; set; }
    /// <summary>是否包含已归档项目（默认 false，仅返回活跃项目）。</summary>
    public bool IncludeArchived { get; set; }
}

public class CreateProjectRequest
{
    public string Identifier { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ParentId { get; set; }
    public int? StatusId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsTemplate { get; set; }
    public int? LifecyclePhaseId { get; set; }
    public string? ClientName { get; set; }
    /// <summary>启用模块清单（不传则用默认模块）。</summary>
    public List<string>? EnabledModules { get; set; }
    /// <summary>从模板项目复制工作包结构（POST /api/projects 时带上）。</summary>
    public int? FromTemplateId { get; set; }
}

public class UpdateProjectRequest
{
    public string? Identifier { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int? ParentId { get; set; }
    public int? StatusId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public bool? IsTemplate { get; set; }
    public int? LifecyclePhaseId { get; set; }
    public string? ClientName { get; set; }
    /// <summary>启用模块清单（null=不修改）。</summary>
    public List<string>? EnabledModules { get; set; }
}

/// <summary>复制项目请求体（可留空，默认沿用源项目名）。</summary>
public class CopyProjectRequest
{
    public string? Identifier { get; set; }
    public string? Name { get; set; }
}

public class ProjectDto
{
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public string Identifier { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? StatusId { get; set; }
    public string? StatusName { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsTemplate { get; set; }
    public int? LifecyclePhaseId { get; set; }
    public string? LifecyclePhaseName { get; set; }
    public string? ClientName { get; set; }
    public List<string> EnabledModules { get; set; } = new();
    public List<ProjectMemberDto> Members { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public int TaskCount { get; set; }
    public int OpenTaskCount { get; set; }
    public bool Favorited { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? ArchivedAt { get; set; }
}

public class ProjectTaskCounts
{
    public int Total { get; set; }
    public int Open { get; set; }
}

// ---------- 项目成员（对齐 OpenProject Membership：一成员多角色） ----------

public class ProjectMemberDto
{
    public Guid UserId { get; set; }
    public string UserDisplayName { get; set; } = string.Empty;
    public List<int> RoleIds { get; set; } = new();
    public List<string> RoleNames { get; set; } = new();
}

public class AddProjectMemberRequest
{
    public Guid UserId { get; set; }
    public List<int> RoleIds { get; set; } = new();
}

public class UpdateProjectMemberRolesRequest
{
    public List<int> RoleIds { get; set; } = new();
}

// ---------- 项目状态 / 生命周期（可配置） ----------

public class ProjectStatusDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#909399";
}

public class ProjectLifecyclePhaseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

/// <summary>项目模块定义（对齐 OpenProject enabled_modules 可选值），key 为模块标识。</summary>
public class ProjectModuleDefDto
{
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}