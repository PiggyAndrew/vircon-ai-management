using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Application.Services;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Entities;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Services;

/// <summary>
/// 工作包服务：CRUD / 状态流转 / 指派 / 工时聚合 / 评论 / 关系 / 关注 / 看板 / 甘特。
/// 对齐统一契约 §6 路由与 OpenProject WorkPackage 设计。
/// </summary>
public partial class WorkPackageService : IWorkPackageService
{
    private readonly HkSzBimDbContext _db;

    public WorkPackageService(HkSzBimDbContext db) => _db = db;

    // ---------- CRUD ----------

    public async Task<IReadOnlyList<WorkPackageDto>> ListAsync(WorkPackageListQuery query, CancellationToken ct = default)
    {
        var wps = await _db.WorkPackages.AsNoTracking()
            .Where(w => query.ProjectId == null || w.ProjectId == query.ProjectId)
            .Where(w => query.TypeId == null || w.TypeId == query.TypeId)
            .Where(w => query.StatusId == null || w.StatusId == query.StatusId)
            .Where(w => query.AssigneeId == null || w.AssigneeId == query.AssigneeId)
            .Where(w => query.ParentId == null || w.ParentId == query.ParentId)
            .Where(w => query.VersionId == null || w.VersionId == query.VersionId)
            .Where(w => string.IsNullOrWhiteSpace(query.Search)
                || w.Subject.Contains(query.Search.Trim())
                || (w.Description != null && w.Description.Contains(query.Search.Trim())))
            .OrderByDescending(w => w.UpdatedAt)
            .ToListAsync(ct);

        return await BuildDtosAsync(wps, ct);
    }

    public async Task<WorkPackageDto?> GetAsync(int id, CancellationToken ct = default)
    {
        var wp = await _db.WorkPackages.AsNoTracking().FirstOrDefaultAsync(w => w.Id == id, ct);
        if (wp is null) return null;
        return (await BuildDtosAsync(new[] { wp }, ct)).First();
    }

    public async Task<WorkPackageDto> CreateAsync(CreateWorkPackageRequest request, Guid createdBy, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Subject))
            throw new BusinessException(400, "工作包标题（Subject）不能为空");

        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == request.ProjectId, ct);
        if (project is null)
            throw new BusinessException(404, "项目不存在");

        var type = await _db.WorkPackageTypes.FirstOrDefaultAsync(t => t.Id == request.TypeId, ct);
        if (type is null)
            throw new BusinessException(400, "工作包类型不存在");

        if (request.ParentId.HasValue)
        {
            var parent = await _db.WorkPackages.FirstOrDefaultAsync(w => w.Id == request.ParentId, ct);
            if (parent is null)
                throw new BusinessException(400, "父工作包不存在");
            if (parent.ProjectId != request.ProjectId)
                throw new BusinessException(400, "父工作包必须属于同一项目");
        }

        var statusId = request.StatusId ?? await DefaultStatusIdAsync(ct);
        var priorityId = request.PriorityId ?? await DefaultPriorityIdAsync(ct);

        var wp = new WorkPackage
        {
            ProjectId = request.ProjectId,
            ParentId = request.ParentId,
            TypeId = request.TypeId,
            Subject = request.Subject.Trim(),
            Description = request.Description,
            StatusId = statusId,
            PriorityId = priorityId,
            AssigneeId = request.AssigneeId,
            ResponsibleId = request.ResponsibleId,
            AuthorId = createdBy,
            StartDate = NormalizeUtc(request.StartDate),
            DueDate = NormalizeUtc(request.DueDate),
            DurationDays = request.DurationDays,
            EstimatedHours = request.EstimatedHours,
            LoggedHours = 0,
            PercentDone = 0,
            VersionId = request.VersionId,
            CategoryId = request.CategoryId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.WorkPackages.Add(wp);
        await _db.SaveChangesAsync(ct);

        await AddJournalAsync(wp.Id, createdBy, JournalActions.Create,
            $"创建工作包「{wp.Subject}」", null, ct);

        return (await BuildDtosAsync(new[] { wp }, ct)).First();
    }

    public async Task<WorkPackageDto> UpdateAsync(int id, UpdateWorkPackageRequest request, Guid updatedBy, CancellationToken ct = default)
    {
        var wp = await _db.WorkPackages.FirstOrDefaultAsync(w => w.Id == id, ct);
        if (wp is null)
            throw new BusinessException(404, "工作包不存在");

        var changed = new List<string>();
        if (!string.IsNullOrWhiteSpace(request.Subject) && request.Subject.Trim() != wp.Subject)
        {
            wp.Subject = request.Subject.Trim();
            changed.Add("标题");
        }
        if (request.Description != null)
        {
            wp.Description = request.Description;
            changed.Add("描述");
        }
        if (request.ParentId.HasValue)
        {
            if (request.ParentId == id)
                throw new BusinessException(400, "工作包不能作为自己的父级");
            var parent = await _db.WorkPackages.FirstOrDefaultAsync(w => w.Id == request.ParentId, ct);
            if (parent is null || parent.ProjectId != wp.ProjectId)
                throw new BusinessException(400, "父工作包不存在或不属于同一项目");
            wp.ParentId = request.ParentId;
            changed.Add("父级");
        }
        if (request.TypeId.HasValue)
        {
            wp.TypeId = request.TypeId.Value;
            changed.Add("类型");
        }
        if (request.PriorityId.HasValue)
        {
            wp.PriorityId = request.PriorityId.Value;
            changed.Add("优先级");
        }
        if (request.AssigneeId.HasValue)
        {
            wp.AssigneeId = request.AssigneeId.Value == Guid.Empty ? null : request.AssigneeId.Value;
            changed.Add("负责人");
        }
        if (request.StartDate != null)
        {
            wp.StartDate = NormalizeUtc(request.StartDate);
            changed.Add("开始日期");
        }
        if (request.DueDate != null)
        {
            wp.DueDate = NormalizeUtc(request.DueDate);
            changed.Add("截止日期");
        }
        if (request.DurationDays.HasValue)
        {
            wp.DurationDays = request.DurationDays.Value;
            changed.Add("工期");
        }
        if (request.EstimatedHours.HasValue)
        {
            wp.EstimatedHours = request.EstimatedHours.Value;
            changed.Add("预估工时");
        }
        if (request.PercentDone.HasValue)
        {
            if (request.PercentDone is < 0 or > 100)
                throw new BusinessException(400, "完成度必须在 0-100 之间");
            wp.PercentDone = request.PercentDone.Value;
            changed.Add("完成度");
        }
        if (request.VersionId != null)
        {
            wp.VersionId = request.VersionId.Value;
            changed.Add("版本");
        }
        if (request.CategoryId != null)
        {
            wp.CategoryId = request.CategoryId.Value;
            changed.Add("类别");
        }

        wp.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        await AddJournalAsync(wp.Id, updatedBy, JournalActions.Update,
            changed.Count == 0 ? "更新工作包" : $"更新字段：{string.Join("、", changed)}", null, ct);

        return (await BuildDtosAsync(new[] { wp }, ct)).First();
    }

    public async Task DeleteAsync(int id, Guid deletedBy, CancellationToken ct = default)
    {
        var wp = await _db.WorkPackages.FirstOrDefaultAsync(w => w.Id == id, ct);
        if (wp is null)
            throw new BusinessException(404, "工作包不存在");

        if (await _db.WorkPackages.AnyAsync(w => w.ParentId == id, ct))
            throw new BusinessException(409, "该工作包存在子工作包，请先删除子级");

        _db.WorkPackages.Remove(wp);
        await _db.SaveChangesAsync(ct);
    }

    // ---------- 状态流转 / 指派 / 自定义字段 / 关注 ----------

    public async Task<WorkPackageDto> ChangeStatusAsync(int id, int statusId, Guid userId, CancellationToken ct = default)
    {
        var wp = await _db.WorkPackages.FirstOrDefaultAsync(w => w.Id == id, ct);
        if (wp is null)
            throw new BusinessException(404, "工作包不存在");

        var target = await _db.Statuses.FirstOrDefaultAsync(s => s.Id == statusId, ct);
        if (target is null)
            throw new BusinessException(400, "目标状态不存在");

        var transitions = await _db.WorkflowTransitions.AsNoTracking().ToListAsync(ct);
        var from = await _db.Statuses.AsNoTracking().FirstOrDefaultAsync(s => s.Id == wp.StatusId, ct);
        WorkflowValidator.EnsureCanTransition(
            transitions, wp.StatusId, statusId,
            from?.Name ?? wp.StatusId.ToString(), target.Name);

        wp.StatusId = statusId;
        if (target.IsClosed)
            wp.PercentDone = 100;
        wp.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        await AddJournalAsync(wp.Id, userId, JournalActions.Status,
            $"状态流转：{from?.Name ?? wp.StatusId.ToString()} → {target.Name}", null, ct);

        return (await BuildDtosAsync(new[] { wp }, ct)).First();
    }

    public async Task<WorkPackageDto> AssignAsync(int id, Guid? assigneeId, Guid userId, CancellationToken ct = default)
    {
        var wp = await _db.WorkPackages.FirstOrDefaultAsync(w => w.Id == id, ct);
        if (wp is null)
            throw new BusinessException(404, "工作包不存在");

        if (assigneeId.HasValue && assigneeId != Guid.Empty)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == assigneeId.Value, ct);
            if (user is null)
                throw new BusinessException(404, "执行人不存在");
        }

        wp.AssigneeId = assigneeId == Guid.Empty ? null : assigneeId;
        wp.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        await AddJournalAsync(wp.Id, userId, JournalActions.Assign,
            assigneeId.HasValue ? "指派负责人" : "取消负责人", null, ct);

        return (await BuildDtosAsync(new[] { wp }, ct)).First();
    }

    public async Task<WorkPackageDto> SetResponsibleAsync(int id, Guid? responsibleId, Guid userId, CancellationToken ct = default)
    {
        var wp = await _db.WorkPackages.FirstOrDefaultAsync(w => w.Id == id, ct);
        if (wp is null)
            throw new BusinessException(404, "工作包不存在");

        if (responsibleId.HasValue && responsibleId != Guid.Empty)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == responsibleId.Value, ct);
            if (user is null)
                throw new BusinessException(404, "责任人不存在");
        }

        wp.ResponsibleId = responsibleId == Guid.Empty ? null : responsibleId;
        wp.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        await AddJournalAsync(wp.Id, userId, JournalActions.Assign,
            responsibleId.HasValue ? "设置责任人" : "取消责任人", null, ct);

        return (await BuildDtosAsync(new[] { wp }, ct)).First();
    }

    public async Task<IReadOnlyList<int>> GetAllowedNextStatusesAsync(int id, CancellationToken ct = default)
    {
        var wp = await _db.WorkPackages.AsNoTracking().FirstOrDefaultAsync(w => w.Id == id, ct);
        if (wp is null)
            throw new BusinessException(404, "工作包不存在");

        var transitions = await _db.WorkflowTransitions.AsNoTracking().ToListAsync(ct);
        return WorkflowValidator.AllowedNextStatuses(transitions, wp.StatusId);
    }

    public async Task<WorkPackageDto> UpdateCustomValuesAsync(int id, UpdateCustomValuesRequest request, Guid userId, CancellationToken ct = default)
    {
        var wp = await _db.WorkPackages.FirstOrDefaultAsync(w => w.Id == id, ct);
        if (wp is null)
            throw new BusinessException(404, "工作包不存在");

        var existing = await _db.CustomValues.Where(v => v.WorkPackageId == id).ToListAsync(ct);
        _db.CustomValues.RemoveRange(existing);

        if (request.Values is { Count: > 0 })
        {
            var fieldIds = request.Values.Select(v => v.CustomFieldId).Distinct().ToList();
            var known = await _db.CustomFields.Where(f => fieldIds.Contains(f.Id)).Select(f => f.Id).ToListAsync(ct);
            foreach (var value in request.Values)
            {
                if (!known.Contains(value.CustomFieldId))
                    throw new BusinessException(400, $"自定义字段 {value.CustomFieldId} 不存在");
                _db.CustomValues.Add(new CustomValue
                {
                    CustomFieldId = value.CustomFieldId,
                    WorkPackageId = id,
                    Value = value.Value
                });
            }
        }

        wp.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        await AddJournalAsync(wp.Id, userId, JournalActions.Update, "更新自定义字段", null, ct);
        return (await BuildDtosAsync(new[] { wp }, ct)).First();
    }

    public async Task<IReadOnlyList<Guid>> ToggleWatcherAsync(int id, Guid userId, CancellationToken ct = default)
    {
        await EnsureExistsAsync(id, ct);

        var watcher = await _db.Watchers.FirstOrDefaultAsync(w => w.WorkPackageId == id && w.UserId == userId, ct);
        if (watcher is null)
            _db.Watchers.Add(new Watcher { WorkPackageId = id, UserId = userId });
        else
            _db.Watchers.Remove(watcher);
        await _db.SaveChangesAsync(ct);

        return await _db.Watchers.Where(w => w.WorkPackageId == id).Select(w => w.UserId).ToListAsync(ct);
    }
}