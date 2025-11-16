using JwtAuthTutorial.Domain.Entities;
using JwtAuthTutorial.Domain.Interfaces;
using JwtAuthTutorial.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace JwtAuthTutorial.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ApplicationDbContext _context;

    public RefreshTokenRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<RefreshToken?> GetByTokenAsync(string token)
    {
        return await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == token);
    }

    public async Task<RefreshToken> CreateAsync(RefreshToken refreshToken)
    {
        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync();
        return refreshToken;
    }

    public async Task<RefreshToken> UpdateAsync(RefreshToken refreshToken)
    {
        _context.RefreshTokens.Update(refreshToken);
        await _context.SaveChangesAsync();
        return refreshToken;
    }

    public async Task RevokeAllUserTokensAsync(int userId, string reason)
    {
        var tokens = await _context.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.IsActive)
            .ToListAsync();

        foreach (var token in tokens)
        {
            token.IsRevoked = true;
            token.RevokedReason = reason;
        }

        await _context.SaveChangesAsync();
    }

    public async Task RevokeTokenAsync(RefreshToken token, string? replacedByToken = null, string? reason = null)
    {
        token.IsRevoked = true;
        token.RevokedReason = reason;
        if (!string.IsNullOrEmpty(replacedByToken))
        {
            token.ReplacedByToken = replacedByToken;
        }

        await UpdateAsync(token);
    }

    public async Task<List<RefreshToken>> GetUserActiveTokensAsync(int userId)
    {
        return await _context.RefreshTokens
            .Where(rt => rt.UserId == userId && rt.IsActive)
            .ToListAsync();
    }
}

