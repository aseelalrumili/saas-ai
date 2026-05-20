using JamiyatiSaaS.Application.DTOs;

namespace JamiyatiSaaS.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<LoginResponse> RegisterAsync(RegisterRequest request);
    Task<LoginResponse> RefreshTokenAsync(RefreshTokenRequest request);
    Task LogoutAsync(int userId);
    Task ChangePasswordAsync(int userId, ChangePasswordRequest request);
}
