using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Application.Services;
using HkSzBim.Domain.Enums;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Services;

/// <summary>资源仪表盘聚合服务：EF 取数 → 交给 ResourceMetricsCalculator 纯计算。</summary>
public class ResourceMetricsService : IResourceMetricsService
{
    private readonly HkSzBimDbContext _db;

    public ResourceMetricsService(HkSzBimDbContext db) => _db = db;

    public async Task<ResourceMetricsDto> GetMetricsAsync(int? teamId, CancellationToken ct = default)
    {
        var teamsQuery = _db.Teams.AsNoTracking();
        if (teamId.HasValue)
            teamsQuery = teamsQuery.Where(t => t.Id == teamId.Value);

        var teams = await teamsQuery
            .Select(t => new ResourceTeamInput
            {
                TeamId = t.Id,
                TeamName = t.Name,
                Kind = t.Kind,
                PairTeamId = t.PairTeamId
            })
            .ToListAsync(ct);

        var membersQuery = _db.Users.AsNoTracking();
        if (teamId.HasValue)
            membersQuery = membersQuery.Where(u => u.TeamId == teamId.Value);

        var users = await membersQuery
            .Select(u => new ResourceMemberInput
            {
                UserId = u.Id,
                DisplayName = u.DisplayName,
                TeamId = u.TeamId,
                Skills = u.Skills
            })
            .ToListAsync(ct);

        // 用户角色（取主角色；P1 每用户单角色）
        var roleNames = await _db.UserRoles
            .Join(_db.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, r.Name })
            .ToListAsync(ct);
        var roleByUser = roleNames
            .GroupBy(x => x.UserId)
            .ToDictionary(g => g.Key, g => g.First().Name);

        var tasks = await _db.Tasks.AsNoTracking()
            .Where(t => t.AssignedToId != null)
            .Select(t => new ResourceTaskInput
            {
                AssignedToId = t.AssignedToId!.Value,
                TaskStatus = t.TaskStatus,
                SlaDeadline = t.SlaDeadline,
                StdHours = t.StdHours
            })
            .ToListAsync(ct);

        var input = new ResourceMetricsInput
        {
            Now = DateTime.UtcNow,
            Teams = teams,
            Members = users.Select(u =>
            {
                u.Role = roleByUser.TryGetValue(u.UserId, out var role) ? role : string.Empty;
                return u;
            }).ToList(),
            Tasks = tasks
        };

        return ResourceMetricsCalculator.Compute(input);
    }
}
