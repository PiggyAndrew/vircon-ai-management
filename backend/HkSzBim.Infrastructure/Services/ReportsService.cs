using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Enums;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Services;

public class ReportsService : IReportsService
{
    private readonly HkSzBimDbContext _db;

    public ReportsService(HkSzBimDbContext db)
    {
        _db = db;
    }

    public async Task<MonthlyReportDto> GetMonthlyAsync(int year, int month, CancellationToken ct = default)
    {
        var start = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(1);

        var tasks = await _db.Tasks.AsNoTracking()
            .Where(t => t.SlaDeadline >= start && t.SlaDeadline < end)
            .ToListAsync(ct);
        var timesheets = await _db.Timesheets.AsNoTracking()
            .Where(t => t.WorkDate >= start && t.WorkDate < end)
            .ToListAsync(ct);
        var teams = await _db.Teams.AsNoTracking().OrderBy(t => t.Id).ToListAsync(ct);
        var userTeam = await _db.Users.AsNoTracking()
            .Where(u => u.TeamId.HasValue)
            .ToDictionaryAsync(u => u.Id, u => u.TeamId!.Value, ct);

        var doneTasks = tasks.Where(t => t.TaskStatus == TaskState.Done).ToList();

        var report = new MonthlyReportDto
        {
            Year = year,
            Month = month,
            TotalTasks = tasks.Count,
            CompletedTasks = doneTasks.Count,
            OverdueCount = tasks.Count(t => t.IsOverdue),
            StandardHours = tasks.Sum(t => t.StdHours),
            ActualHours = timesheets.Sum(t => t.Hours),
            DailyCompleted = doneTasks
                .GroupBy(t => t.SlaDeadline.Day)
                .OrderBy(g => g.Key)
                .Select(g => new DailyTaskDto
                {
                    Date = $"{year:D4}-{month:D2}-{g.Key:D2}",
                    Completed = g.Count()
                })
                .ToList()
        };

        report.ByTeam = teams.Select(team =>
        {
            var teamTasks = tasks
                .Where(t => t.AssignedToId.HasValue
                    && userTeam.TryGetValue(t.AssignedToId.Value, out var tid)
                    && tid == team.Id)
                .ToList();
            var teamTimes = timesheets
                .Where(t => userTeam.TryGetValue(t.UserId, out var tid) && tid == team.Id)
                .ToList();

            return new TeamMonthlyDto
            {
                TeamId = team.Id,
                TeamName = team.Name,
                CompletedTasks = teamTasks.Count(t => t.TaskStatus == TaskState.Done),
                StandardHours = teamTasks.Sum(t => t.StdHours),
                ActualHours = teamTimes.Sum(t => t.Hours),
                OverdueCount = teamTasks.Count(t => t.IsOverdue)
            };
        }).ToList();

        return report;
    }
}