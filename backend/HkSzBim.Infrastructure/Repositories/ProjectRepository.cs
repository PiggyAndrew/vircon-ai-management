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

    public async Task<Project?> GetByCodeAsync(string code, CancellationToken ct = default) =>
        await _db.Projects.FirstOrDefaultAsync(p => p.Code == code, ct);
}