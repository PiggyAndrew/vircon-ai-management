using HkSzBim.Domain.Enums;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HkSzBim.Infrastructure.Jobs;

public class OverdueScanJob
{
    private readonly HkSzBimDbContext _db;
    private readonly ILogger<OverdueScanJob> _logger;

    public OverdueScanJob(HkSzBimDbContext db, ILogger<OverdueScanJob> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task ExecuteAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var overdueTasks = await _db.Tasks
            .Where(t => t.SlaDeadline < now && t.TaskStatus != TaskState.Done)
            .ToListAsync(ct);

        foreach (var task in overdueTasks)
        {
            _logger.LogWarning(
                "逾期扫描：任务 {TaskId} 已逾期（{Title}），SLA 截止 {Deadline}，当前状态 {Status}，指派 {AssigneeId}",
                task.Id, task.Title, task.SlaDeadline, task.TaskStatus, task.AssignedToId);
        }
    }
}