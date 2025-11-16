using JwtAuthTutorial.Application.DTOs;

namespace JwtAuthTutorial.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, string role = "User");
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request);
    Task LogoutAsync(int userId);
    Task LogoutAllDevicesAsync(int userId);
}

