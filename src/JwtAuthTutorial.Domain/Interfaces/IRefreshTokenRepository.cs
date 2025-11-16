using JwtAuthTutorial.Domain.Entities;

namespace JwtAuthTutorial.Domain.Interfaces;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<RefreshToken> CreateAsync(RefreshToken refreshToken);
    Task<RefreshToken> UpdateAsync(RefreshToken refreshToken);
    Task RevokeAllUserTokensAsync(int userId, string reason);
    Task RevokeTokenAsync(RefreshToken token, string? replacedByToken = null, string? reason = null);
    Task<List<RefreshToken>> GetUserActiveTokensAsync(int userId);
}

