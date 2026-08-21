using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly HkSzBimDbContext _db;

    public RoleRepository(HkSzBimDbContext db) => _db = db;

    public async Task<IReadOnlyList<Role>> GetProjectRolesAsync(CancellationToken ct = default) =>
        await _db.ProjectRoles.AsNoTracking().OrderBy(r => r.Id).ToListAsync(ct);

    public async Task<Role?> GetProjectRoleAsync(int id, CancellationToken ct = default) =>
        await _db.ProjectRoles.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task AddProjectRoleAsync(Role role, CancellationToken ct = default)
    {
        _db.ProjectRoles.Add(role);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateProjectRoleAsync(Role role, CancellationToken ct = default)
    {
        _db.ProjectRoles.Update(role);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteProjectRoleAsync(Role role, CancellationToken ct = default)
    {
        _db.ProjectRoles.Remove(role);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<GlobalRole>> GetGlobalRolesAsync(CancellationToken ct = default) =>
        await _db.GlobalRoles.AsNoTracking().OrderBy(r => r.Id).ToListAsync(ct);

    public async Task<GlobalRole?> GetGlobalRoleAsync(int id, CancellationToken ct = default) =>
        await _db.GlobalRoles.FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task AddGlobalRoleAsync(GlobalRole role, CancellationToken ct = default)
    {
        _db.GlobalRoles.Add(role);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateGlobalRoleAsync(GlobalRole role, CancellationToken ct = default)
    {
        _db.GlobalRoles.Update(role);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteGlobalRoleAsync(GlobalRole role, CancellationToken ct = default)
    {
        _db.GlobalRoles.Remove(role);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<UserGlobalRole>> GetUserGlobalRolesAsync(CancellationToken ct = default) =>
        await _db.UserGlobalRoles.AsNoTracking().OrderBy(g => g.UserId).ToListAsync(ct);

    public async Task<UserGlobalRole?> GetUserGlobalRoleAsync(Guid userId, CancellationToken ct = default) =>
        await _db.UserGlobalRoles.FirstOrDefaultAsync(g => g.UserId == userId, ct);

    public async Task AddUserGlobalRoleAsync(UserGlobalRole binding, CancellationToken ct = default)
    {
        _db.UserGlobalRoles.Add(binding);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateUserGlobalRoleAsync(UserGlobalRole binding, CancellationToken ct = default)
    {
        _db.UserGlobalRoles.Update(binding);
        await _db.SaveChangesAsync(ct);
    }
}