using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Entities;
using Version = HkSzBim.Domain.Entities.Version;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Services;

/// <summary>工作包配置服务：类型 / 状态 / 优先级 / 版本 / 类别 / 工作流 / 自定义字段。</summary>
public class WorkPackageSettingsService : IWorkPackageSettingsService
{
    private readonly HkSzBimDbContext _db;

    public WorkPackageSettingsService(HkSzBimDbContext db) => _db = db;

    // ---------- 类型 ----------

    public async Task<IReadOnlyList<WorkPackageTypeDto>> ListTypesAsync(CancellationToken ct = default) =>
        await _db.WorkPackageTypes.AsNoTracking().OrderBy(t => t.Id)
            .Select(t => new WorkPackageTypeDto
            {
                Id = t.Id, Name = t.Name, Kind = t.Kind,
                IsMilestone = t.IsMilestone, IsDefault = t.IsDefault
            })
            .ToListAsync(ct);

    public async Task<WorkPackageTypeDto> AddTypeAsync(WorkPackageTypeDto request, CancellationToken ct = default)
    {
        ValidateTypeKind(request.Kind);
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new BusinessException(400, "类型名称不能为空");
        if (await _db.WorkPackageTypes.AnyAsync(t => t.Name == request.Name.Trim(), ct))
            throw new BusinessException(409, $"类型「{request.Name}」已存在");

        var entity = new WorkPackageType
        {
            Name = request.Name.Trim(),
            Kind = request.Kind,
            IsMilestone = request.IsMilestone,
            IsDefault = request.IsDefault
        };
        _db.WorkPackageTypes.Add(entity);
        await _db.SaveChangesAsync(ct);

        return new WorkPackageTypeDto
        {
            Id = entity.Id, Name = entity.Name, Kind = entity.Kind,
            IsMilestone = entity.IsMilestone, IsDefault = entity.IsDefault
        };
    }

    // ---------- 状态 ----------

    public async Task<IReadOnlyList<WpStatusDto>> ListStatusesAsync(CancellationToken ct = default) =>
        await _db.Statuses.AsNoTracking().OrderBy(s => s.Id)
            .Select(s => new WpStatusDto
            {
                Id = s.Id, Name = s.Name, IsClosed = s.IsClosed,
                IsDefault = s.IsDefault, Color = s.Color
            })
            .ToListAsync(ct);

    public async Task<WpStatusDto> AddStatusAsync(WpStatusDto request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new BusinessException(400, "状态名称不能为空");
        if (await _db.Statuses.AnyAsync(s => s.Name == request.Name.Trim(), ct))
            throw new BusinessException(409, $"状态「{request.Name}」已存在");

        var entity = new Status
        {
            Name = request.Name.Trim(),
            IsClosed = request.IsClosed,
            IsDefault = request.IsDefault,
            Color = string.IsNullOrWhiteSpace(request.Color) ? "#909399" : request.Color
        };
        _db.Statuses.Add(entity);
        await _db.SaveChangesAsync(ct);

        return new WpStatusDto
        {
            Id = entity.Id, Name = entity.Name, IsClosed = entity.IsClosed,
            IsDefault = entity.IsDefault, Color = entity.Color
        };
    }

    public async Task<WpStatusDto> UpdateStatusAsync(int id, WpStatusDto request, CancellationToken ct = default)
    {
        var entity = await _db.Statuses.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (entity is null)
            throw new BusinessException(404, "状态不存在");

        if (!string.IsNullOrWhiteSpace(request.Name))
            entity.Name = request.Name.Trim();
        entity.IsClosed = request.IsClosed;
        entity.IsDefault = request.IsDefault;
        if (!string.IsNullOrWhiteSpace(request.Color))
            entity.Color = request.Color;
        await _db.SaveChangesAsync(ct);

        return new WpStatusDto
        {
            Id = entity.Id, Name = entity.Name, IsClosed = entity.IsClosed,
            IsDefault = entity.IsDefault, Color = entity.Color
        };
    }

    // ---------- 优先级 ----------

    public async Task<IReadOnlyList<WpPriorityDto>> ListPrioritiesAsync(CancellationToken ct = default) =>
        await _db.Priorities.AsNoTracking().OrderBy(p => p.Position)
            .Select(p => new WpPriorityDto { Id = p.Id, Name = p.Name, Position = p.Position })
            .ToListAsync(ct);

    // ---------- 版本 ----------

    public async Task<IReadOnlyList<WpVersionDto>> ListVersionsAsync(int? projectId, CancellationToken ct = default) =>
        await _db.Versions.AsNoTracking()
            .Where(v => projectId == null || v.ProjectId == projectId)
            .OrderBy(v => v.Id)
            .Select(v => new WpVersionDto
            {
                Id = v.Id, ProjectId = v.ProjectId, Name = v.Name,
                StartDate = v.StartDate, DueDate = v.DueDate, Description = v.Description
            })
            .ToListAsync(ct);

    public async Task<WpVersionDto> AddVersionAsync(CreateWpVersionRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new BusinessException(400, "版本名称不能为空");
        if (await _db.Projects.FirstOrDefaultAsync(p => p.Id == request.ProjectId, ct) is null)
            throw new BusinessException(404, "项目不存在");
        if (await _db.Versions.AnyAsync(v => v.ProjectId == request.ProjectId && v.Name == request.Name.Trim(), ct))
            throw new BusinessException(409, $"版本「{request.Name}」已存在");

        var entity = new Version
        {
            ProjectId = request.ProjectId,
            Name = request.Name.Trim(),
            StartDate = request.StartDate,
            DueDate = request.DueDate,
            Description = request.Description
        };
        _db.Versions.Add(entity);
        await _db.SaveChangesAsync(ct);

        return new WpVersionDto
        {
            Id = entity.Id, ProjectId = entity.ProjectId, Name = entity.Name,
            StartDate = entity.StartDate, DueDate = entity.DueDate, Description = entity.Description
        };
    }

    // ---------- 类别 ----------

    public async Task<IReadOnlyList<WpCategoryDto>> ListCategoriesAsync(int? projectId, CancellationToken ct = default) =>
        await _db.Categories.AsNoTracking()
            .Where(c => projectId == null || c.ProjectId == projectId)
            .OrderBy(c => c.Id)
            .Select(c => new WpCategoryDto { Id = c.Id, ProjectId = c.ProjectId, Name = c.Name })
            .ToListAsync(ct);

    public async Task<WpCategoryDto> AddCategoryAsync(CreateWpCategoryRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new BusinessException(400, "类别名称不能为空");
        if (await _db.Projects.FirstOrDefaultAsync(p => p.Id == request.ProjectId, ct) is null)
            throw new BusinessException(404, "项目不存在");
        if (await _db.Categories.AnyAsync(c => c.ProjectId == request.ProjectId && c.Name == request.Name.Trim(), ct))
            throw new BusinessException(409, $"类别「{request.Name}」已存在");

        var entity = new Category { ProjectId = request.ProjectId, Name = request.Name.Trim() };
        _db.Categories.Add(entity);
        await _db.SaveChangesAsync(ct);

        return new WpCategoryDto { Id = entity.Id, ProjectId = entity.ProjectId, Name = entity.Name };
    }

    // ---------- 工作流 ----------

    public async Task<IReadOnlyList<WorkflowTransitionDto>> ListWorkflowsAsync(CancellationToken ct = default) =>
        await _db.WorkflowTransitions.AsNoTracking().OrderBy(t => t.Id)
            .Select(t => new WorkflowTransitionDto
            {
                Id = t.Id, FromStatusId = t.FromStatusId, ToStatusId = t.ToStatusId, RoleName = t.RoleName
            })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<WorkflowTransitionDto>> UpdateWorkflowsAsync(UpdateWorkflowRequest request, CancellationToken ct = default)
    {
        var statusIds = (await _db.Statuses.AsNoTracking().Select(s => s.Id).ToListAsync(ct)).ToHashSet();
        foreach (var t in request.Transitions)
        {
            if (!statusIds.Contains(t.FromStatusId) || !statusIds.Contains(t.ToStatusId))
                throw new BusinessException(400, $"流转 {t.FromStatusId} → {t.ToStatusId} 引用了不存在的状态");
        }

        var existing = await _db.WorkflowTransitions.ToListAsync(ct);
        _db.WorkflowTransitions.RemoveRange(existing);

        var seq = 1;
        foreach (var t in request.Transitions)
        {
            _db.WorkflowTransitions.Add(new WorkflowTransition
            {
                Id = seq++,
                FromStatusId = t.FromStatusId,
                ToStatusId = t.ToStatusId,
                RoleName = string.IsNullOrWhiteSpace(t.RoleName) ? null : t.RoleName
            });
        }
        await _db.SaveChangesAsync(ct);

        return await ListWorkflowsAsync(ct);
    }

    // ---------- 自定义字段 ----------

    public async Task<IReadOnlyList<CustomFieldDto>> ListCustomFieldsAsync(CancellationToken ct = default)
    {
        var fields = await _db.CustomFields.AsNoTracking().OrderBy(f => f.Id).ToListAsync(ct);
        return fields.Select(ToDto).ToList();
    }

    public async Task<CustomFieldDto> AddCustomFieldAsync(CreateCustomFieldRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new BusinessException(400, "自定义字段名称不能为空");
        var allowedTypes = new[] { "text", "number", "date", "select", "bool" };
        if (!allowedTypes.Contains(request.FieldType))
            throw new BusinessException(400, $"不支持的字段类型：{request.FieldType}");
        if (await _db.CustomFields.AnyAsync(f => f.Name == request.Name.Trim(), ct))
            throw new BusinessException(409, $"字段「{request.Name}」已存在");

        var entity = new CustomField
        {
            Name = request.Name.Trim(),
            FieldType = request.FieldType,
            PossibleValues = request.PossibleValues is { Count: > 0 }
                ? System.Text.Json.JsonSerializer.Serialize(request.PossibleValues)
                : null
        };
        _db.CustomFields.Add(entity);
        await _db.SaveChangesAsync(ct);

        return ToDto(entity);
    }

    private static void ValidateTypeKind(string kind)
    {
        if (!WorkPackageTypeKinds.All.Contains(kind))
            throw new BusinessException(400, $"不支持的类型 kind：{kind}");
    }

    private static CustomFieldDto ToDto(CustomField f) => new()
    {
        Id = f.Id,
        Name = f.Name,
        FieldType = f.FieldType,
        PossibleValues = string.IsNullOrEmpty(f.PossibleValues)
            ? null
            : System.Text.Json.JsonSerializer.Deserialize<List<string>>(f.PossibleValues) ?? new List<string>()
    };
}