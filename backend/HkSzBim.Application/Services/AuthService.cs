using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace HkSzBim.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly JwtSettings _jwt;

    public AuthService(
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IOptions<JwtSettings> jwt)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _jwt = jwt.Value;
    }

    public async Task<AuthResult?> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByNameAsync(request.Username);
        if (user is null) return null;

        var valid = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!valid) return null;

        var role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? string.Empty;
        var token = BuildToken(user, role);
        return new AuthResult { Token = token, User = ToDto(user, role) };
    }

    public async Task<AuthResult> RegisterAsync(RegisterRequest request)
    {
        var user = new AppUser
        {
            UserName = request.Username,
            DisplayName = request.DisplayName,
            TeamId = request.TeamId,
            Email = request.Username
        };

        var created = await _userManager.CreateAsync(user, request.Password);
        if (!created.Succeeded)
            throw new InvalidOperationException(string.Join("; ", created.Errors.Select(e => e.Description)));

        if (!string.IsNullOrEmpty(request.Role))
            await _userManager.AddToRoleAsync(user, request.Role);

        var role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? string.Empty;
        return new AuthResult { Token = BuildToken(user, role), User = ToDto(user, role) };
    }

    public async Task<UserInfoDto?> GetMeAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null) return null;
        var role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? string.Empty;
        return ToDto(user, role);
    }

    private string BuildToken(AppUser user, string role)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.DisplayName),
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString())
        };

        if (!string.IsNullOrEmpty(role))
            claims.Add(new Claim(ClaimTypes.Role, role));
        if (user.TeamId.HasValue)
            claims.Add(new Claim("teamId", user.TeamId.Value.ToString()));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwt.ExpireMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static UserInfoDto ToDto(AppUser user, string role) => new()
    {
        UserId = user.Id,
        Username = user.UserName ?? string.Empty,
        DisplayName = user.DisplayName,
        Role = role,
        TeamId = user.TeamId
    };
}
