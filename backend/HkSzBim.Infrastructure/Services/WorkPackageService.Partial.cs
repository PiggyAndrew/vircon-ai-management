using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Services;

public partial class WorkPackageService
{
    // ---------- 关系 ----------

    public async Task<IReadOnlyList<WorkPackageRelationDto>> ListRelationsAsync(int id, CancellationToken ct = default)
    {
        await EnsureExistsAsync(id, ct);
        return await _db.WorkPackageRelations.AsNoTracking()
            .Where(r => r.FromId == id || r.ToId == id)
            .OrderBy(r => r.Id)
            .Select(r => new WorkPackageRelationDto
            {
                Id = r.Id,
                FromId = r.FromId,
                ToId = r.ToId,
                RelationType = r.RelationType
            })
            .ToListAsync(ct);
    }

    public async Task<WorkPackageRelationDto> AddRelationAsync(int id, CreateWorkPackageRelationRequest request, CancellationToken ct = default)
    {
        await EnsureExistsAsync(id, ct);
        if (!WorkPackageRelationTypes.All.Contains(request.RelationType))
            throw new BusinessException(400, $"不支持的关系类型：{request.RelationType}");
        if (request.ToId == id)
            throw new BusinessException(400, "不能与自身建立关系");
        if (await _db.WorkPackages.FirstOrDefaultAsync(w => w.Id == request.ToId, ct) is null)
            throw new BusinessException(404, "目标工作包不存在");

        var duplicate = await _db.WorkPackageRelations.AnyAsync(
            r => r.FromId == id && r.ToId == request.ToId && r.RelationType == request.RelationType, ct);
        if (duplicate)
            throw new BusinessException(409, "该关系已存在");

        var relation = new WorkPackageRelation
        {
            FromId = id,
            ToId = request.ToId,
            RelationType = request.RelationType
        };
        _db.WorkPackageRelations.Add(relation);
        await _db.SaveChangesAsync(ct);

        return new WorkPackageRelationDto
        {
            Id = relation.Id,
            FromId = relation.FromId,
            ToId = relation.ToId,
            RelationType = relation.RelationType
        };
    }

    public async Task DeleteRelationAsync(int id, int relationId, CancellationToken ct = default)
    {
        var relation = await _db.WorkPackageRelations.FirstOrDefaultAsync(
            r => r.Id == relationId && (r.FromId == id || r.ToId == id), ct);
        if (relation is null)
            throw new BusinessException(404, "关系不存在");
        _db.WorkPackageRelations.Remove(relation);
        await _db.SaveChangesAsync(ct);
    }

    // ---------- 评论 / 活动 ----------

    public async Task<IReadOnlyList<JournalDto>> ListJournalsAsync(int id, CancellationToken ct = default)
    {
        await EnsureExistsAsync(id, ct);
        var journals = await _db.Journals.AsNoTracking()
            .Where(j => j.WorkPackageId == id)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync(ct);

        return await BuildJournalDtosAsync(journals, ct);
    }

    public async Task<JournalDto> AddCommentAsync(int id, string note, Guid userId, CancellationToken ct = default)
    {
        await EnsureExistsAsync(id, ct);
        if (string.IsNullOrWhiteSpace(note))
            throw new BusinessException(400, "评论内容不能为空");

        var journal = new Journal
        {
            WorkPackageId = id,
            UserId = userId,
            Action = JournalActions.Comment,
            Details = "添加评论",
            Note = note,
            CreatedAt = DateTime.UtcNow
        };
        _db.Journals.Add(journal);
        await _db.SaveChangesAsync(ct);

        var dto = (await BuildJournalDtosAsync(new[] { journal }, ct)).First();
        return dto;
    }

    // ---------- 视图：看板 / 甘特 ----------

    public async Task<WorkPackageBoardDto> GetBoardAsync(int? projectId, CancellationToken ct = default)
    {
        var query = new WorkPackageListQuery { ProjectId = projectId };
        var wps = await ListAsync(query, ct);
        var statuses = await _db.Statuses.AsNoTracking().OrderBy(s => s.Id).ToListAsync(ct);

        var board = new WorkPackageBoardDto();
        foreach (var status in statuses)
        {
            board.Columns.Add(new WorkPackageBoardColumn
            {
                StatusId = status.Id,
                StatusName = status.Name,
                Color = status.Color,
                Items = wps.Where(w => w.StatusId == status.Id).ToList()
            });
        }
        return board;
    }

    public async Task<IReadOnlyList<GanttItemDto>> GetGanttAsync(int? projectId, CancellationToken ct = default)
    {
        var wps = await _db.WorkPackages.AsNoTracking()
            .Where(w => projectId == null || w.ProjectId == projectId)
            .OrderBy(w => w.StartDate).ThenBy(w => w.Id)
            .ToListAsync(ct);

        var types = await _db.WorkPackageTypes.AsNoTracking().ToDictionaryAsync(t => t.Id, t => t.Name, ct);
        var relations = await _db.WorkPackageRelations.AsNoTracking().ToListAsync(ct);
        var wpIds = wps.Select(w => w.Id).ToHashSet();

        var itemRelations = relations
            .Where(r => wpIds.Contains(r.FromId) || wpIds.Contains(r.ToId))
            .Select(r => new WorkPackageRelationDto
            {
                Id = r.Id,
                FromId = r.FromId,
                ToId = r.ToId,
                RelationType = r.RelationType
            })
            .ToList();

        return wps.Select(w => new GanttItemDto
        {
            Id = w.Id,
            ProjectId = w.ProjectId,
            ParentId = w.ParentId,
            Subject = w.Subject,
            TypeId = w.TypeId,
            TypeName = types.GetValueOrDefault(w.TypeId) ?? string.Empty,
            StartDate = w.StartDate,
            DueDate = w.DueDate,
            DurationDays = w.DurationDays,
            EstimatedHours = w.EstimatedHours,
            LoggedHours = w.LoggedHours,
            PercentDone = w.PercentDone,
            Relations = itemRelations.Where(r => r.FromId == w.Id || r.ToId == w.Id).ToList()
        }).ToList();
    }

    // ---------- 私有：DTO 组装 ----------

    private async Task<List<WorkPackageDto>> BuildDtosAsync(IReadOnlyCollection<WorkPackage> wps, CancellationToken ct)
    {
        if (wps.Count == 0)
            return new List<WorkPackageDto>();

        var wpIds = wps.Select(w => w.Id).ToHashSet();
        var projectIds = wps.Select(w => w.ProjectId).Distinct().ToList();
        var userIds = wps
            .SelectMany(w => new[] { w.AssigneeId, w.ResponsibleId, (Guid?)w.AuthorId })
            .Where(u => u.HasValue)
            .Select(u => u!.Value)
            .Distinct()
            .ToList();

        var types = await _db.WorkPackageTypes.AsNoTracking().ToDictionaryAsync(t => t.Id, t => t.Name, ct);
        var statuses = await _db.Statuses.AsNoTracking().ToDictionaryAsync(s => s.Id, s => s.Name, ct);
        var priorities = await _db.Priorities.AsNoTracking().ToDictionaryAsync(p => p.Id, p => p.Name, ct);
        var versions = await _db.Versions.AsNoTracking().ToDictionaryAsync(v => v.Id, v => v.Name, ct);
        var categories = await _db.Categories.AsNoTracking().ToDictionaryAsync(c => c.Id, c => c.Name, ct);
        var users = await _db.Users.AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id,
                u => string.IsNullOrEmpty(u.DisplayName) ? u.UserName ?? string.Empty : u.DisplayName, ct);

        var customValues = await _db.CustomValues.AsNoTracking()
            .Where(v => v.WorkPackageId != null && wpIds.Contains(v.WorkPackageId.Value))
            .ToListAsync(ct);
        var watchers = await _db.Watchers.AsNoTracking()
            .Where(w => wpIds.Contains(w.WorkPackageId))
            .ToListAsync(ct);
        var loggedHours = await _db.TimeEntries.AsNoTracking()
            .Where(t => wpIds.Contains(t.WorkPackageId))
            .GroupBy(t => t.WorkPackageId)
            .Select(g => new { WorkPackageId = g.Key, Hours = g.Sum(x => x.Hours) })
            .ToDictionaryAsync(x => x.WorkPackageId, x => x.Hours, ct);

        return wps.Select(w => new WorkPackageDto
        {
            Id = w.Id,
            ProjectId = w.ProjectId,
            ParentId = w.ParentId,
            TypeId = w.TypeId,
            TypeName = types.GetValueOrDefault(w.TypeId) ?? string.Empty,
            Subject = w.Subject,
            Description = w.Description,
            StatusId = w.StatusId,
            StatusName = statuses.GetValueOrDefault(w.StatusId) ?? string.Empty,
            PriorityId = w.PriorityId,
            PriorityName = priorities.GetValueOrDefault(w.PriorityId) ?? string.Empty,
            AssigneeId = w.AssigneeId,
            AssigneeName = w.AssigneeId.HasValue && users.TryGetValue(w.AssigneeId.Value, out var assignee) ? assignee : null,
            ResponsibleId = w.ResponsibleId,
            ResponsibleName = w.ResponsibleId.HasValue && users.TryGetValue(w.ResponsibleId.Value, out var responsible) ? responsible : null,
            AuthorId = w.AuthorId,
            AuthorName = users.GetValueOrDefault(w.AuthorId),
            StartDate = w.StartDate,
            DueDate = w.DueDate,
            DurationDays = w.DurationDays,
            EstimatedHours = w.EstimatedHours,
            LoggedHours = loggedHours.GetValueOrDefault(w.Id),
            PercentDone = w.PercentDone,
            VersionId = w.VersionId,
            VersionName = w.VersionId.HasValue ? versions.GetValueOrDefault(w.VersionId.Value) : null,
            CategoryId = w.CategoryId,
            CategoryName = w.CategoryId.HasValue ? categories.GetValueOrDefault(w.CategoryId.Value) : null,
            CustomValues = customValues
                .Where(v => v.WorkPackageId == w.Id)
                .Select(v => new CustomValueDto { CustomFieldId = v.CustomFieldId, Value = v.Value })
                .ToList(),
            Watchers = watchers.Where(wa => wa.WorkPackageId == w.Id).Select(wa => wa.UserId).ToList(),
            CreatedAt = w.CreatedAt,
            UpdatedAt = w.UpdatedAt
        }).ToList();
    }

    private async Task<List<JournalDto>> BuildJournalDtosAsync(IReadOnlyCollection<Journal> journals, CancellationToken ct)
    {
        if (journals.Count == 0)
            return new List<JournalDto>();

        var userIds = journals.Where(j => j.UserId.HasValue).Select(j => j.UserId!.Value).Distinct().ToList();
        var users = await _db.Users.AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id,
                u => string.IsNullOrEmpty(u.DisplayName) ? u.UserName ?? string.Empty : u.DisplayName, ct);

        return journals.Select(j => new JournalDto
        {
            Id = j.Id,
            WorkPackageId = j.WorkPackageId,
            UserId = j.UserId,
            UserDisplayName = j.UserId.HasValue ? users.GetValueOrDefault(j.UserId.Value) : null,
            Action = j.Action,
            Details = j.Details,
            Note = j.Note,
            CreatedAt = j.CreatedAt
        }).ToList();
    }

    private async Task AddJournalAsync(
        int workPackageId, Guid? userId, string action, string details, string? note, CancellationToken ct)
    {
        _db.Journals.Add(new Journal
        {
            WorkPackageId = workPackageId,
            UserId = userId,
            Action = action,
            Details = details,
            Note = note,
            CreatedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);
    }

    private async Task<int> DefaultStatusIdAsync(CancellationToken ct)
    {
        var status = await _db.Statuses.AsNoTracking().FirstOrDefaultAsync(s => s.IsDefault, ct);
        return status?.Id ?? 1;
    }

    private async Task<int> DefaultPriorityIdAsync(CancellationToken ct)
    {
        var priority = await _db.Priorities.AsNoTracking()
            .OrderBy(p => p.Position).FirstOrDefaultAsync(ct);
        return priority?.Id ?? 2;
    }

    private async Task EnsureExistsAsync(int id, CancellationToken ct)
    {
        if (!await _db.WorkPackages.AsNoTracking().AnyAsync(w => w.Id == id, ct))
            throw new BusinessException(404, "工作包不存在");
    }

    /// <summary>postgres timestamptz 只接受 UTC，入参日期无时区标记时按 UTC 处理。</summary>
    private static DateTime? NormalizeUtc(DateTime? value) =>
        value.HasValue && value.Value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc)
            : value;
}