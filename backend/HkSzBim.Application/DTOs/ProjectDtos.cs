using HkSzBim.Domain.Enums;

namespace HkSzBim.Application.DTOs;

public class ProjectListQuery
{
    public ProjectStatus? Status { get; set; }
    public int? TeamId { get; set; }
}

public class CreateProjectRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public ProjectStatus Status { get; set; } = ProjectStatus.准备;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? BoundaryJson { get; set; }
}

public class UpdateProjectRequest
{
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? ClientName { get; set; }
    public ProjectStatus? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? BoundaryJson { get; set; }
}

public class ProjectDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public ProjectStatus Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? BoundaryJson { get; set; }
    public DateTime CreatedAt { get; set; }
    public int TaskCount { get; set; }
    public int OpenTaskCount { get; set; }
}

public class ProjectTaskCounts
{
    public int Total { get; set; }
    public int Open { get; set; }
}
