using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Repositories;

public class WorkPackageRepository : IWorkPackageRepository
{
    private readonly HkSzBimDbContext _db;

    public WorkPackageRepository(HkSzBimDbContext db) => _db = db;

    public async Task<IReadOnlyList<WorkPackage>> QueryAsync(WorkPackageListQuery query, CancellationToken ct = default)
    {
        var q = _db.WorkPackages.AsNoTracking().AsQueryable();

        if (query.ProjectId.HasValue)
            q = q.Where(w => w.ProjectId == query.ProjectId.Value);
        if (query.TypeId.HasValue)
            q = q.Where(w => w.TypeId == query.TypeId.Value);
        if (query.StatusId.HasValue)
            q = q.Where(w => w.StatusId == query.StatusId.Value);
        if (query.AssigneeId.HasValue)
            q = q.Where(w => w.AssigneeId == query.AssigneeId.Value);
        if (query.ParentId.HasValue)
            q = q.Where(w => w.ParentId == query.ParentId.Value);
        if (query.VersionId.HasValue)
            q = q.Where(w => w.VersionId == query.VersionId.Value);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var keyword = query.Search.Trim();
            q = q.Where(w => w.Subject.Contains(keyword) || (w.Description != null && w.Description.Contains(keyword)));
        }

        return await q.OrderByDescending(w => w.UpdatedAt).ToListAsync(ct);
    }

    public async Task<WorkPackage?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _db.WorkPackages.FirstOrDefaultAsync(w => w.Id == id, ct);

    public async Task<IReadOnlyList<WorkPackage>> GetByProjectAsync(int projectId, CancellationToken ct = default) =>
        await _db.WorkPackages.AsNoTracking()
            .Where(w => w.ProjectId == projectId)
            .OrderBy(w => w.Id)
            .ToListAsync(ct);

    public async Task AddAsync(WorkPackage wp, CancellationToken ct = default)
    {
        _db.WorkPackages.Add(wp);
        await _db.SaveChangesAsync(ct);
    }

    public async Task AddRangeAsync(IEnumerable<WorkPackage> wps, CancellationToken ct = default)
    {
        _db.WorkPackages.AddRange(wps);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(WorkPackage wp, CancellationToken ct = default)
    {
        _db.WorkPackages.Update(wp);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(WorkPackage wp, CancellationToken ct = default)
    {
        _db.WorkPackages.Remove(wp);
        await _db.SaveChangesAsync(ct);
    }
}