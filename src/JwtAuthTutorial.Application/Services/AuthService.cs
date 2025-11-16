using System.Security.Claims;
using JwtAuthTutorial.Application.DTOs;
using JwtAuthTutorial.Application.Interfaces;
using JwtAuthTutorial.Domain.Entities;
using JwtAuthTutorial.Domain.Enums;
using JwtAuthTutorial.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace JwtAuthTutorial.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _configuration = configuration;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, string role = "User")
    {
        // Validate email uniqueness
        if (await _userRepository.ExistsByEmailAsync(request.Email))
        {
            throw new InvalidOperationException("Email is already registered.");
        }

        // Validate username uniqueness
        if (await _userRepository.ExistsByUsernameAsync(request.Username))
        {
            throw new InvalidOperationException("Username is already taken.");
        }

        // Create user
        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            Role = role
        };

        user = await _userRepository.CreateAsync(user);

        // Generate tokens
        var (accessToken, refreshToken, expiresAt) = await GenerateTokensAsync(user);

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            User = MapToUserDto(user)
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        // Find user by email
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        // Verify password
        if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        // Generate tokens
        var (accessToken, refreshToken, expiresAt) = await GenerateTokensAsync(user);

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            User = MapToUserDto(user)
        };
    }

    public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request)
    {
        // Get refresh token from database
        var refreshToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);
        if (refreshToken == null || !refreshToken.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid refresh token.");
        }

        // Revoke the old refresh token (token rotation)
        await _refreshTokenRepository.RevokeTokenAsync(
            refreshToken,
            replacedByToken: null,
            reason: "Replaced by new token");

        // Get user
        var user = refreshToken.User;
        if (user == null)
        {
            throw new InvalidOperationException("User not found for refresh token.");
        }

        // Generate new tokens
        var (accessToken, newRefreshToken, expiresAt) = await GenerateTokensAsync(user);

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken,
            ExpiresAt = expiresAt,
            User = MapToUserDto(user)
        };
    }

    public async Task LogoutAsync(int userId)
    {
        // Get all active tokens for the user
        var activeTokens = await _refreshTokenRepository.GetUserActiveTokensAsync(userId);
        
        // Revoke all tokens
        foreach (var token in activeTokens)
        {
            await _refreshTokenRepository.RevokeTokenAsync(
                token,
                reason: "User logout");
        }
    }

    public async Task LogoutAllDevicesAsync(int userId)
    {
        await _refreshTokenRepository.RevokeAllUserTokensAsync(userId, "User logout from all devices");
    }

    private async Task<(string AccessToken, string RefreshToken, DateTime ExpiresAt)> GenerateTokensAsync(User user)
    {
        // Create claims
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        // Generate access token
        var accessToken = _jwtTokenService.GenerateAccessToken(claims);

        // Generate refresh token
        var refreshTokenString = _jwtTokenService.GenerateRefreshToken();

        // Calculate expiration
        var expiresAt = DateTime.UtcNow.AddMinutes(Convert.ToDouble(
            _configuration["Jwt:AccessTokenExpirationMinutes"] ?? "15"));

        // Save refresh token to database
        var refreshTokenExpirationDays = Convert.ToInt32(
            _configuration["Jwt:RefreshTokenExpirationDays"] ?? "7");

        var refreshToken = new RefreshToken
        {
            Token = refreshTokenString,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddDays(refreshTokenExpirationDays)
        };

        await _refreshTokenRepository.CreateAsync(refreshToken);

        return (accessToken, refreshTokenString, expiresAt);
    }

    private static UserDto MapToUserDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };
    }
}

