using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly HkSzBimDbContext _db;

    public ProjectRepository(HkSzBimDbContext db) => _db = db;

    public async Task<Project?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _db.Projects.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Project?> GetByIdentifierAsync(string identifier, CancellationToken ct = default) =>
        await _db.Projects.FirstOrDefaultAsync(p => p.Identifier == identifier, ct);

    public async Task<IReadOnlyList<Project>> QueryAsync(ProjectListQuery query, CancellationToken ct = default)
    {
        var q = _db.Projects.AsQueryable();

        // 默认只返回活跃项目；IncludeArchived=true 时返回全部
        if (!query.IncludeArchived)
            q = q.Where(p => p.IsActive);

        if (query.StatusId.HasValue)
            q = q.Where(p => p.StatusId == query.StatusId.Value);
        if (query.IsTemplate.HasValue)
            q = q.Where(p => p.IsTemplate == query.IsTemplate.Value);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var keyword = query.Search.Trim();
            q = q.Where(p => p.Name.Contains(keyword) || p.Identifier.Contains(keyword));
        }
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
                Open = g.Count(t => t.TaskStatus != HkSzBim.Domain.Enums.TaskState.Done)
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

    public async Task DeleteAsync(Project project, CancellationToken ct = default)
    {
        _db.Projects.Remove(project);
        await _db.SaveChangesAsync(ct);
    }

    // ---------- 成员 ----------

    public async Task<IReadOnlyList<ProjectMember>> GetMembersAsync(int projectId, CancellationToken ct = default) =>
        await _db.ProjectMembers.AsNoTracking()
            .Where(m => m.ProjectId == projectId)
            .OrderBy(m => m.UserId)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<ProjectMember>> GetAllMembersAsync(CancellationToken ct = default) =>
        await _db.ProjectMembers.AsNoTracking().ToListAsync(ct);

    public async Task<ProjectMember?> GetMemberAsync(int projectId, Guid userId, CancellationToken ct = default) =>
        await _db.ProjectMembers.FirstOrDefaultAsync(m => m.ProjectId == projectId && m.UserId == userId, ct);

    public async Task AddMemberAsync(ProjectMember member, CancellationToken ct = default)
    {
        _db.ProjectMembers.Add(member);
        await _db.SaveChangesAsync(ct);
    }

    public async Task RemoveMemberAsync(ProjectMember member, CancellationToken ct = default)
    {
        _db.ProjectMembers.Remove(member);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Role>> GetProjectRolesAsync(CancellationToken ct = default) =>
        await _db.ProjectRoles.AsNoTracking().OrderBy(r => r.Id).ToListAsync(ct);

    public async Task<IReadOnlyDictionary<Guid, string>> GetDisplayNamesAsync(
        IReadOnlyCollection<Guid> userIds, CancellationToken ct = default)
    {
        if (userIds.Count == 0)
            return new Dictionary<Guid, string>();

        return await _db.Users.AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id,
                u => string.IsNullOrEmpty(u.DisplayName) ? u.UserName ?? string.Empty : u.DisplayName, ct);
    }

    // ---------- 项目状态 / 生命周期 ----------

    public async Task<IReadOnlyList<ProjectStatusDef>> GetProjectStatusDefsAsync(CancellationToken ct = default) =>
        await _db.ProjectStatusDefs.AsNoTracking().OrderBy(s => s.Id).ToListAsync(ct);

    public async Task<IReadOnlyList<ProjectLifecyclePhase>> GetLifecyclePhasesAsync(CancellationToken ct = default) =>
        await _db.ProjectLifecyclePhases.AsNoTracking().OrderBy(l => l.Id).ToListAsync(ct);

    // ---------- 收藏 ----------

    public async Task<bool> IsFavoritedAsync(int projectId, Guid userId, CancellationToken ct = default) =>
        await _db.Favorites.AnyAsync(f => f.ProjectId == projectId && f.UserId == userId, ct);

    public async Task AddFavoriteAsync(int projectId, Guid userId, CancellationToken ct = default)
    {
        if (await IsFavoritedAsync(projectId, userId, ct)) return;
        _db.Favorites.Add(new Favorite { ProjectId = projectId, UserId = userId });
        await _db.SaveChangesAsync(ct);
    }

    public async Task RemoveFavoriteAsync(int projectId, Guid userId, CancellationToken ct = default)
    {
        var fav = await _db.Favorites.FirstOrDefaultAsync(f => f.ProjectId == projectId && f.UserId == userId, ct);
        if (fav is null) return;
        _db.Favorites.Remove(fav);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<List<int>> GetFavoritedProjectIdsAsync(Guid userId, CancellationToken ct = default) =>
        await _db.Favorites.AsNoTracking()
            .Where(f => f.UserId == userId)
            .Select(f => f.ProjectId)
            .ToListAsync(ct);
}