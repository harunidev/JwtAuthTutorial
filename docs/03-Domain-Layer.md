# Domain Layer

The Domain Layer is the core of our application. It contains business entities, interfaces, and enums that represent the core concepts of our authentication system.

## Entities

### User Entity

The `User` entity represents a user in our system.

```csharp
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation property
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
```

**Key Points:**
- `PasswordHash`: Never store plain text passwords
- `Role`: Default role is "User"
- `RefreshTokens`: One-to-many relationship with refresh tokens

### RefreshToken Entity

The `RefreshToken` entity stores refresh tokens in the database.

```csharp
public class RefreshToken
{
    public int Id { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRevoked { get; set; } = false;
    public bool IsUsed { get; set; } = false;
    public string? ReplacedByToken { get; set; }
    public string? RevokedReason { get; set; }

    // Foreign key
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // Computed properties
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsActive => !IsRevoked && !IsUsed && !IsExpired;
}
```

**Key Points:**
- `IsRevoked`: Token was explicitly revoked (logout, security breach)
- `IsUsed`: Token was used and replaced (token rotation)
- `ReplacedByToken`: Links to the new token that replaced this one
- `IsActive`: Computed property for easy validation

## Enums

### Role Enum

```csharp
public static class Role
{
    public const string Admin = "Admin";
    public const string User = "User";
}
```

**Note**: Using a static class with constants instead of an enum allows for easier extension and database storage.

## Interfaces

### IUserRepository

Defines operations for user data access.

```csharp
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByUsernameAsync(string username);
    Task<User> CreateAsync(User user);
    Task<User> UpdateAsync(User user);
    Task<bool> ExistsByEmailAsync(string email);
    Task<bool> ExistsByUsernameAsync(string username);
}
```

### IRefreshTokenRepository

Defines operations for refresh token data access.

```csharp
public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<RefreshToken> CreateAsync(RefreshToken refreshToken);
    Task<RefreshToken> UpdateAsync(RefreshToken refreshToken);
    Task RevokeAllUserTokensAsync(int userId, string reason);
    Task RevokeTokenAsync(RefreshToken token, string? replacedByToken = null, string? reason = null);
    Task<List<RefreshToken>> GetUserActiveTokensAsync(int userId);
}
```

### IPasswordHasher

Defines password hashing operations.

```csharp
public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hashedPassword);
}
```

### IJwtTokenService

Defines JWT token operations.

```csharp
public interface IJwtTokenService
{
    string GenerateAccessToken(IEnumerable<Claim> claims);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
```

## Why Interfaces?

Interfaces provide:
1. **Abstraction**: Hide implementation details
2. **Testability**: Easy to mock for unit tests
3. **Flexibility**: Can swap implementations
4. **Dependency Inversion**: High-level modules don't depend on low-level modules

## Domain Layer Rules

1. **No Dependencies**: Domain layer should not reference other layers
2. **Pure C#**: No framework-specific code
3. **Business Logic**: Core business rules belong here
4. **Interfaces**: Define contracts, not implementations

## Next Steps

- [Infrastructure Layer](04-Infrastructure-Layer.md) - Implement repositories and services
- [Application Layer](05-Application-Layer.md) - Create business logic and DTOs

