using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Enums;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HkSzBim.Infrastructure.Jobs;

public class OverdueScanJob
{
    private readonly HkSzBimDbContext _db;
    private readonly IDashboardNotifier _notifier;
    private readonly ILogger<OverdueScanJob> _logger;

    public OverdueScanJob(HkSzBimDbContext db, IDashboardNotifier notifier, ILogger<OverdueScanJob> logger)
    {
        _db = db;
        _notifier = notifier;
        _logger = logger;
    }

    public async Task ScanAsync()
    {
        var now = DateTime.UtcNow;
        var overdueProjectIds = await _db.Tasks.AsNoTracking()
            .Where(t => t.SlaDeadline < now && t.TaskStatus != TaskState.Done)
            .GroupBy(t => t.ProjectId)
            .Select(g => g.Key)
            .ToListAsync();

        if (overdueProjectIds.Count == 0)
            return;

        var projectCodes = await _db.Projects.AsNoTracking()
            .Where(p => overdueProjectIds.Contains(p.Id))
            .Select(p => p.Code)
            .ToListAsync();

        await _notifier.NotifyDashboardUpdatedAsync(new DashboardUpdatePayload
        {
            At = now,
            Reason = "overdue-scan",
            ProjectCodes = projectCodes
        });

        _logger.LogInformation("逾期扫描命中 {Count} 个项目，已推送 dashboard.updated", projectCodes.Count);
    }
}