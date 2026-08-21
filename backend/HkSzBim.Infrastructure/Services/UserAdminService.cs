using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Services;

/// <summary>用户管理服务（Admin 后台，对齐前端 mock/admin.ts users CRUD + 全局角色分配）。</summary>
public class UserAdminService : IUserAdminService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly HkSzBim.Infrastructure.Data.HkSzBimDbContext _db;

    public UserAdminService(UserManager<AppUser> userManager, HkSzBim.Infrastructure.Data.HkSzBimDbContext db)
    {
        _userManager = userManager;
        _db = db;
    }

    public async Task<IReadOnlyList<UserAdminDto>> ListAsync(CancellationToken ct = default)
    {
        var users = await _db.Users.AsNoTracking().OrderBy(u => u.UserName).ToListAsync(ct);
        var result = new List<UserAdminDto>(users.Count);
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add(ToDto(user, roles.ToList()));
        }
        return result;
    }

    public async Task<IReadOnlyList<AssignableUserDto>> ListAssignableAsync(CancellationToken ct = default)
    {
        var users = await _db.Users.AsNoTracking()
            .OrderBy(u => u.UserName)
            .Select(u => new AssignableUserDto
            {
                UserId = u.Id,
                Username = u.UserName ?? string.Empty,
                DisplayName = u.DisplayName
            })
            .ToListAsync(ct);
        return users;
    }

    public async Task<UserAdminDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
            throw new BusinessException(400, "用户名不能为空");
        if (string.IsNullOrWhiteSpace(request.Password))
            throw new BusinessException(400, "密码不能为空");

        var user = new AppUser
        {
            UserName = request.Username.Trim(),
            DisplayName = string.IsNullOrWhiteSpace(request.DisplayName) ? request.Username.Trim() : request.DisplayName.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? request.Username.Trim() : request.Email.Trim(),
            TeamId = request.TeamId
        };

        var created = await _userManager.CreateAsync(user, request.Password);
        if (!created.Succeeded)
            throw new BusinessException(400, string.Join("；", created.Errors.Select(e => e.Description)));

        if (!string.IsNullOrWhiteSpace(request.Role))
        {
            var added = await _userManager.AddToRoleAsync(user, request.Role);
            if (!added.Succeeded)
                throw new BusinessException(400, string.Join("；", added.Errors.Select(e => e.Description)));
        }

        return ToDto(user, string.IsNullOrWhiteSpace(request.Role) ? new List<string>() : new List<string> { request.Role });
    }

    public async Task<UserAdminDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null)
            throw new BusinessException(404, "用户不存在");

        if (!string.IsNullOrWhiteSpace(request.DisplayName))
            user.DisplayName = request.DisplayName.Trim();
        if (request.Email is not null)
            user.Email = request.Email.Trim();
        if (request.TeamId.HasValue)
            user.TeamId = request.TeamId;

        var updated = await _userManager.UpdateAsync(user);
        if (!updated.Succeeded)
            throw new BusinessException(400, string.Join("；", updated.Errors.Select(e => e.Description)));

        var roles = await _userManager.GetRolesAsync(user);
        return ToDto(user, roles.ToList());
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null)
            throw new BusinessException(404, "用户不存在");
        await _userManager.DeleteAsync(user);
    }

    private static UserAdminDto ToDto(AppUser user, List<string> roles) => new()
    {
        UserId = user.Id,
        Username = user.UserName ?? string.Empty,
        DisplayName = user.DisplayName,
        Email = user.Email,
        TeamId = user.TeamId,
        Roles = roles
    };
}