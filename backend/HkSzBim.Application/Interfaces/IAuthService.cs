using HkSzBim.Application.DTOs;

namespace HkSzBim.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResult?> LoginAsync(LoginRequest request);
    Task<AuthResult> RegisterAsync(RegisterRequest request);
    Task<UserInfoDto?> GetMeAsync(Guid userId);
}
