using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly HkSzBimDbContext _db;

    public TaskRepository(HkSzBimDbContext db) => _db = db;

    public async Task<IReadOnlyList<TaskItem>> QueryAsync(TaskListQuery query, CancellationToken ct = default)
    {
        var q = _db.Tasks.AsQueryable();

        if (query.ProjectId.HasValue)
            q = q.Where(t => t.ProjectId == query.ProjectId.Value);
        if (query.AssigneeId.HasValue)
            q = q.Where(t => t.AssignedToId == query.AssigneeId.Value);
        if (query.Status.HasValue)
            q = q.Where(t => t.TaskStatus == query.Status.Value);

        return await q.OrderByDescending(t => t.CreatedAt).ToListAsync(ct);
    }

    public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task AddAsync(TaskItem task, CancellationToken ct = default)
    {
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(TaskItem task, CancellationToken ct = default)
    {
        _db.Tasks.Update(task);
        await _db.SaveChangesAsync(ct);
    }
}