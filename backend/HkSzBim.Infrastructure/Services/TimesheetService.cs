using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Services;

public class TimesheetService : ITimesheetService
{
    private readonly HkSzBimDbContext _db;

    public TimesheetService(HkSzBimDbContext db)
    {
        _db = db;
    }

    public async Task<List<TimesheetDto>> QueryAsync(
        Guid? userId, int? projectId, DateTime? from, DateTime? to, CancellationToken ct = default)
    {
        var query = _db.Timesheets.AsNoTracking();
        if (userId.HasValue) query = query.Where(t => t.UserId == userId.Value);
        if (projectId.HasValue) query = query.Where(t => t.ProjectId == projectId.Value);
        if (from.HasValue) query = query.Where(t => t.WorkDate >= from.Value);
        if (to.HasValue) query = query.Where(t => t.WorkDate <= to.Value);

        var items = await query.OrderByDescending(t => t.WorkDate).ToListAsync(ct);
        return await MapAsync(items, ct);
    }

    public async Task<TimesheetDto> CreateAsync(Guid userId, CreateTimesheetRequest request, CancellationToken ct = default)
    {
        if (request.Hours <= 0 || request.Hours > 24)
            throw new InvalidOperationException("工时须大于 0 且不超过 24 小时");

        var entity = new Timesheet
        {
            UserId = userId,
            ProjectId = request.ProjectId,
            TaskId = request.TaskId,
            WorkDate = NormalizeUtc(request.WorkDate),
            Hours = request.Hours,
            Note = request.Note,
            CreatedAt = DateTime.UtcNow
        };

        _db.Timesheets.Add(entity);
        await _db.SaveChangesAsync(ct);

        var mapped = await MapAsync(new[] { entity }, ct);
        return mapped.First();
    }

    /// <summary>postgres timestamptz 只接受 UTC，入参日期无时区标记时按 UTC 处理。</summary>
    private static DateTime NormalizeUtc(DateTime value) =>
        value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(value, DateTimeKind.Utc) : value;

    private async Task<List<TimesheetDto>> MapAsync(IEnumerable<Timesheet> items, CancellationToken ct)
    {
        var list = items.ToList();
        var userIds = list.Select(t => t.UserId).Distinct().ToList();
        var projectIds = list.Select(t => t.ProjectId).Distinct().ToList();

        var users = await _db.Users
            .Where(u => userIds.Contains(u.Id))
            .Select(u => new { u.Id, Name = string.IsNullOrEmpty(u.DisplayName) ? u.UserName : u.DisplayName })
            .ToDictionaryAsync(u => u.Id, u => u.Name ?? string.Empty, ct);

        var projects = await _db.Projects
            .Where(p => projectIds.Contains(p.Id))
            .Select(p => new { p.Id, p.Identifier, p.Name })
            .ToDictionaryAsync(p => p.Id, ct);

        return list.Select(t => new TimesheetDto
        {
            Id = t.Id,
            UserId = t.UserId,
            UserDisplayName = users.TryGetValue(t.UserId, out var name) ? name : string.Empty,
            ProjectId = t.ProjectId,
            ProjectCode = projects.TryGetValue(t.ProjectId, out var p) ? p.Identifier : string.Empty,
            ProjectName = projects.TryGetValue(t.ProjectId, out var pn) ? pn.Name : string.Empty,
            TaskId = t.TaskId,
            WorkDate = t.WorkDate,
            Hours = t.Hours,
            Note = t.Note
        }).ToList();
    }
}