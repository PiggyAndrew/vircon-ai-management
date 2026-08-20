using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;

namespace HkSzBim.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projects;

    public ProjectService(IProjectRepository projects) => _projects = projects;

    public async Task<IReadOnlyList<ProjectDto>> ListAsync(ProjectListQuery query, CancellationToken ct = default)
    {
        var projects = await _projects.QueryAsync(query, ct);
        var counts = await _projects.GetTaskCountsAsync(projects.Select(p => p.Id).ToList(), ct);

        return projects
            .Select(p => ToDto(p, counts.GetValueOrDefault(p.Id)))
            .ToList();
    }

    public async Task<ProjectDto?> GetAsync(int id, CancellationToken ct = default)
    {
        var project = await _projects.GetByIdAsync(id, ct);
        if (project is null) return null;

        var counts = await _projects.GetTaskCountsAsync(new[] { id }, ct);
        return ToDto(project, counts.GetValueOrDefault(id));
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectRequest request, CancellationToken ct = default)
    {
        var code = (request.Code ?? string.Empty).Trim();
        if (code.Length == 0)
            throw new BusinessException(400, "项目编号（Code）不能为空");
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new BusinessException(400, "项目名称不能为空");
        if (string.IsNullOrWhiteSpace(request.ClientName))
            throw new BusinessException(400, "甲方名称不能为空");
        ValidateDates(request.StartDate, request.EndDate);

        // Code 是飞书订单关联键，必须唯一
        var existing = await _projects.GetByCodeAsync(code, ct);
        if (existing is not null)
            throw new BusinessException(409, $"项目编号 {code} 已存在（Code 唯一，且为飞书订单关联键）");

        var project = new Project
        {
            Code = code,
            Name = request.Name.Trim(),
            ClientName = request.ClientName.Trim(),
            Status = request.Status,
            StartDate = NormalizeUtc(request.StartDate),
            EndDate = NormalizeUtc(request.EndDate),
            BoundaryJson = request.BoundaryJson,
            CreatedAt = DateTime.UtcNow
        };

        await _projects.AddAsync(project, ct);
        return ToDto(project, new ProjectTaskCounts());
    }

    public async Task<ProjectDto> UpdateAsync(int id, UpdateProjectRequest request, CancellationToken ct = default)
    {
        var project = await _projects.GetByIdAsync(id, ct);
        if (project is null)
            throw new BusinessException(404, "项目不存在");

        var code = request.Code is null ? project.Code : request.Code.Trim();
        if (code.Length == 0)
            throw new BusinessException(400, "项目编号（Code）不能为空");
        var name = request.Name is null ? project.Name : request.Name.Trim();
        if (name.Length == 0)
            throw new BusinessException(400, "项目名称不能为空");
        var clientName = request.ClientName is null ? project.ClientName : request.ClientName.Trim();
        if (clientName.Length == 0)
            throw new BusinessException(400, "甲方名称不能为空");

        // 改码时校验唯一（不影响自身记录）
        if (!string.Equals(code, project.Code, StringComparison.Ordinal))
        {
            var conflict = await _projects.GetByCodeAsync(code, ct);
            if (conflict is not null && conflict.Id != id)
                throw new BusinessException(409, $"项目编号 {code} 已被项目 {conflict.Id} 使用");
        }

        var startDate = NormalizeUtc(request.StartDate) ?? project.StartDate;
        var endDate = NormalizeUtc(request.EndDate) ?? project.EndDate;
        ValidateDates(startDate, endDate);

        project.Code = code;
        project.Name = name;
        project.ClientName = clientName;
        if (request.Status.HasValue)
            project.Status = request.Status.Value;
        project.StartDate = startDate;
        project.EndDate = endDate;
        if (request.BoundaryJson is not null)
            project.BoundaryJson = request.BoundaryJson;

        await _projects.UpdateAsync(project, ct);

        var counts = await _projects.GetTaskCountsAsync(new[] { id }, ct);
        return ToDto(project, counts.GetValueOrDefault(id));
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

    private static ProjectDto ToDto(Project project, ProjectTaskCounts? counts) => new()
    {
        Id = project.Id,
        Code = project.Code,
        Name = project.Name,
        ClientName = project.ClientName,
        Status = project.Status,
        StatusName = project.Status.ToString(),
        StartDate = project.StartDate,
        EndDate = project.EndDate,
        BoundaryJson = project.BoundaryJson,
        CreatedAt = project.CreatedAt,
        TaskCount = counts?.Total ?? 0,
        OpenTaskCount = counts?.Open ?? 0
    };
}
