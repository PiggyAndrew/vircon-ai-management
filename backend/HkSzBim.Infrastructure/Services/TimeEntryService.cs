using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Services;

/// <summary>时间追踪服务（TimeEntry，替代旧 Timesheet 体系），记工时联动工作包已记工时与进度。</summary>
public class TimeEntryService : ITimeEntryService
{
    private readonly HkSzBimDbContext _db;

    public TimeEntryService(HkSzBimDbContext db) => _db = db;

    public async Task<IReadOnlyList<TimeEntryDto>> QueryAsync(TimeEntryListQuery query, CancellationToken ct = default)
    {
        var q = _db.TimeEntries.AsNoTracking().AsQueryable();
        if (query.WorkPackageId.HasValue)
            q = q.Where(t => t.WorkPackageId == query.WorkPackageId.Value);
        if (query.ProjectId.HasValue)
            q = q.Where(t => t.ProjectId == query.ProjectId.Value);
        if (query.UserId.HasValue)
            q = q.Where(t => t.UserId == query.UserId.Value);
        if (query.From.HasValue)
            q = q.Where(t => t.SpentOn >= query.From.Value);
        if (query.To.HasValue)
            q = q.Where(t => t.SpentOn <= query.To.Value);

        var items = await q.OrderByDescending(t => t.SpentOn).ToListAsync(ct);
        return await BuildDtosAsync(items, ct);
    }

    public async Task<IReadOnlyList<SpentTimeRowDto>> SpentTimeAsync(TimeEntryListQuery query, CancellationToken ct = default)
    {
        var q = _db.TimeEntries.AsNoTracking().AsQueryable();
        if (query.WorkPackageId.HasValue)
            q = q.Where(t => t.WorkPackageId == query.WorkPackageId.Value);
        if (query.ProjectId.HasValue)
            q = q.Where(t => t.ProjectId == query.ProjectId.Value);
        if (query.UserId.HasValue)
            q = q.Where(t => t.UserId == query.UserId.Value);
        if (query.From.HasValue)
            q = q.Where(t => t.SpentOn >= query.From.Value);
        if (query.To.HasValue)
            q = q.Where(t => t.SpentOn <= query.To.Value);

        return await q
            .GroupBy(t => new { t.ProjectId, t.WorkPackageId, t.UserId })
            .Select(g => new SpentTimeRowDto
            {
                ProjectId = g.Key.ProjectId,
                WorkPackageId = g.Key.WorkPackageId,
                UserId = g.Key.UserId,
                Hours = g.Sum(x => x.Hours)
            })
            .OrderBy(r => r.ProjectId)
            .ToListAsync(ct);
    }

    public async Task<TimeEntryDto> CreateAsync(CreateTimeEntryRequest request, Guid userId, CancellationToken ct = default)
    {
        if (request.Hours <= 0 || request.Hours > 24)
            throw new BusinessException(400, "工时须大于 0 且不超过 24 小时");

        var wp = await _db.WorkPackages.FirstOrDefaultAsync(w => w.Id == request.WorkPackageId, ct);
        if (wp is null)
            throw new BusinessException(404, "工作包不存在");
        if (request.ProjectId != wp.ProjectId)
            throw new BusinessException(400, "项目与工作包不匹配");

        var entity = new TimeEntry
        {
            WorkPackageId = request.WorkPackageId,
            ProjectId = request.ProjectId,
            UserId = userId,
            SpentOn = NormalizeUtc(request.SpentOn),
            Hours = request.Hours,
            ActivityId = request.ActivityId,
            Comment = request.Comment,
            CreatedAt = DateTime.UtcNow
        };
        _db.TimeEntries.Add(entity);
        await _db.SaveChangesAsync(ct);

        // 联动：更新工作包已记工时与进度估算（对齐前端 mock/actions.ts createTimeEntry）
        var total = await _db.TimeEntries.Where(t => t.WorkPackageId == request.WorkPackageId)
            .SumAsync(t => (decimal?)t.Hours, ct) ?? 0;
        wp.LoggedHours = total;
        if (wp.EstimatedHours is > 0)
            wp.PercentDone = Math.Min(100, (int)Math.Round(total / wp.EstimatedHours.Value * 100));
        wp.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        var dto = (await BuildDtosAsync(new[] { entity }, ct)).First();
        return dto;
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _db.TimeEntries.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (entity is null)
            throw new BusinessException(404, "工时记录不存在");

        _db.TimeEntries.Remove(entity);
        await _db.SaveChangesAsync(ct);

        // 联动刷新工作包已记工时
        var total = await _db.TimeEntries.Where(t => t.WorkPackageId == entity.WorkPackageId)
            .SumAsync(t => (decimal?)t.Hours, ct) ?? 0;
        var wp = await _db.WorkPackages.FirstOrDefaultAsync(w => w.Id == entity.WorkPackageId, ct);
        if (wp is not null)
        {
            wp.LoggedHours = total;
            wp.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }

    private async Task<List<TimeEntryDto>> BuildDtosAsync(IReadOnlyCollection<TimeEntry> items, CancellationToken ct)
    {
        if (items.Count == 0)
            return new List<TimeEntryDto>();

        var userIds = items.Select(t => t.UserId).Distinct().ToList();
        var wpIds = items.Select(t => t.WorkPackageId).Distinct().ToList();

        var users = await _db.Users.AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id,
                u => string.IsNullOrEmpty(u.DisplayName) ? u.UserName ?? string.Empty : u.DisplayName, ct);
        var subjects = await _db.WorkPackages.AsNoTracking()
            .Where(w => wpIds.Contains(w.Id))
            .ToDictionaryAsync(w => w.Id, w => w.Subject, ct);

        return items.Select(t => new TimeEntryDto
        {
            Id = t.Id,
            WorkPackageId = t.WorkPackageId,
            WorkPackageSubject = subjects.GetValueOrDefault(t.WorkPackageId),
            ProjectId = t.ProjectId,
            UserId = t.UserId,
            UserDisplayName = users.GetValueOrDefault(t.UserId) ?? string.Empty,
            SpentOn = t.SpentOn,
            Hours = t.Hours,
            ActivityId = t.ActivityId,
            Comment = t.Comment,
            CreatedAt = t.CreatedAt
        }).ToList();
    }

    private static DateTime NormalizeUtc(DateTime value) =>
        value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(value, DateTimeKind.Utc) : value;
}