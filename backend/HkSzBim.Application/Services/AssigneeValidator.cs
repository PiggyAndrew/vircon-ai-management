using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace HkSzBim.Application.Services;

public class AssigneeValidator : IAssigneeValidator
{
    private readonly UserManager<AppUser> _userManager;

    public AssigneeValidator(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<AssigneeInfo?> FindAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null) return null;

        var role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? string.Empty;
        return new AssigneeInfo
        {
            UserId = user.Id,
            DisplayName = user.DisplayName,
            Role = role,
            TeamId = user.TeamId
        };
    }
}