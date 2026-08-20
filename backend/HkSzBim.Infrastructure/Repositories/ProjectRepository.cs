using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using HkSzBim.Domain.Enums;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly HkSzBimDbContext _db;

    public ProjectRepository(HkSzBimDbContext db) => _db = db;

    public async Task<Project?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _db.Projects.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Project?> GetByCodeAsync(string code, CancellationToken ct = default) =>
        await _db.Projects.FirstOrDefaultAsync(p => p.Code == code, ct);

    public async Task<IReadOnlyList<Project>> QueryAsync(ProjectListQuery query, CancellationToken ct = default)
    {
        var q = _db.Projects.AsQueryable();

        if (query.Status.HasValue)
            q = q.Where(p => p.Status == query.Status.Value);
        if (query.TeamId.HasValue)
        {
            // teamId 语义：该团队成员（任务执行人 AppUser.TeamId）在该项目下有承接任务
            var teamId = query.TeamId.Value;
            q = q.Where(p => _db.Tasks.Any(t =>
                t.ProjectId == p.Id &&
                t.AssignedToId != null &&
                _db.Users.Any(u => u.Id == t.AssignedToId && u.TeamId == teamId)));
        }

        return await q.OrderBy(p => p.Id).ToListAsync(ct);
    }

    public async Task<IReadOnlyDictionary<int, ProjectTaskCounts>> GetTaskCountsAsync(
        IReadOnlyCollection<int> projectIds, CancellationToken ct = default)
    {
        if (projectIds.Count == 0)
            return new Dictionary<int, ProjectTaskCounts>();

        var rows = await _db.Tasks.AsNoTracking()
            .Where(t => projectIds.Contains(t.ProjectId))
            .GroupBy(t => t.ProjectId)
            .Select(g => new
            {
                ProjectId = g.Key,
                Total = g.Count(),
                Open = g.Count(t => t.TaskStatus != TaskState.Done)
            })
            .ToListAsync(ct);

        return rows.ToDictionary(
            r => r.ProjectId,
            r => new ProjectTaskCounts { Total = r.Total, Open = r.Open });
    }

    public async Task AddAsync(Project project, CancellationToken ct = default)
    {
        _db.Projects.Add(project);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Project project, CancellationToken ct = default)
    {
        _db.Projects.Update(project);
        await _db.SaveChangesAsync(ct);
    }
}
