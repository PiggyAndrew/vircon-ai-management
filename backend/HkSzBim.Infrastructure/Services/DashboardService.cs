using HkSzBim.Application.Dashboard;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Enums;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly HkSzBimDbContext _db;

    public DashboardService(HkSzBimDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardOverviewDto> GetOverviewAsync(Guid? userId, string role, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var weekStart = now.Date.AddDays(-6);

        var tasks = await _db.Tasks.AsNoTracking().ToListAsync(ct);
        var projects = await _db.Projects.AsNoTracking().OrderBy(p => p.Identifier).ToListAsync(ct);
        var teams = await _db.Teams.AsNoTracking().OrderBy(t => t.Id).ToListAsync(ct);
        var userTeam = await _db.Users.AsNoTracking()
            .Where(u => u.TeamId.HasValue)
            .ToDictionaryAsync(u => u.Id, u => u.TeamId!.Value, ct);

        var visibleTeamIds = teams.Select(t => t.Id).ToHashSet();
        if (role == Roles.SzMember && userId.HasValue && userTeam.TryGetValue(userId.Value, out var myTeam))
            visibleTeamIds = new HashSet<int> { myTeam };

        var summary = new DashboardSummaryDto
        {
            TotalTasks = tasks.Count,
            InProgress = tasks.Count(t => t.TaskStatus == TaskState.InProgress),
            Done = tasks.Count(t => t.TaskStatus == TaskState.Done),
            DoneThisWeek = tasks.Count(t => t.TaskStatus == TaskState.Done && t.SlaDeadline >= weekStart),
            Overdue = tasks.Count(t => t.IsOverdue)
        };

        var matrix = new DashboardMatrixDto
        {
            Projects = projects.Select(p => new ProjectBriefDto
            {
                ProjectId = p.Id,
                Code = p.Identifier,
                Name = p.Name,
                ClientName = p.ClientName,
                Status = p.StatusId?.ToString() ?? string.Empty
            }).ToList(),
            Rows = teams
                .Where(t => visibleTeamIds.Contains(t.Id))
                .Select(team => new TeamMatrixRowDto
                {
                    TeamId = team.Id,
                    TeamName = team.Name,
                    Kind = team.Kind.ToString().ToUpperInvariant(),
                    PairTeamId = team.PairTeamId ?? 0,
                    Cells = projects.Select(proj =>
                    {
                        var teamTasks = tasks
                            .Where(t => t.ProjectId == proj.Id
                                && t.AssignedToId.HasValue
                                && userTeam.TryGetValue(t.AssignedToId.Value, out var tid)
                                && tid == team.Id)
                            .ToList();

                        var done = teamTasks.Count(t => t.TaskStatus == TaskState.Done);
                        var overdue = teamTasks.Count(t => t.IsOverdue);

                        return new MatrixCellDto
                        {
                            ProjectId = proj.Id,
                            TaskCount = teamTasks.Count,
                            DoneCount = done,
                            CompletionRate = DashboardRatingRules.CompletionRate(teamTasks.Count, done),
                            OverdueCount = overdue,
                            Rating = DashboardRatingRules.Rate(teamTasks.Count, done, overdue).ToString()
                        };
                    }).ToList()
                }).ToList()
        };

        return new DashboardOverviewDto
        {
            Summary = summary,
            Matrix = matrix,
            GeneratedAt = now
        };
    }
}