using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Repositories;

public class AiRunRepository : IAiRunRepository
{
    private readonly HkSzBimDbContext _db;

    public AiRunRepository(HkSzBimDbContext db) => _db = db;

    public async Task<IReadOnlyList<AiAgentRun>> ListRunsAsync(CancellationToken ct = default) =>
        await _db.AiAgentRuns.AsNoTracking().OrderByDescending(r => r.CreatedAt).ToListAsync(ct);

    public async Task<AiAgentRun?> GetAsync(int id, CancellationToken ct = default) =>
        await _db.AiAgentRuns.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task AddAsync(AiAgentRun run, CancellationToken ct = default)
    {
        _db.AiAgentRuns.Add(run);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(AiAgentRun run, CancellationToken ct = default)
    {
        _db.AiAgentRuns.Update(run);
        await _db.SaveChangesAsync(ct);
    }
}