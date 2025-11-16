# Infrastructure Layer

The Infrastructure Layer implements the interfaces defined in the Domain Layer. It handles data persistence, external services, and framework-specific concerns.

## Database Context

### ApplicationDbContext

Entity Framework Core DbContext for database operations.

```csharp
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure entities...
    }
}
```

**Key Configuration:**
- Unique indexes on `Email` and `Username`
- Cascade delete for refresh tokens when user is deleted
- String length constraints

## Repositories

### UserRepository

Implements `IUserRepository` using Entity Framework Core.

```csharp
public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Email == email);
    }
    // ... other methods
}
```

**Key Points:**
- Uses `Include()` to eagerly load related entities
- Async methods for better performance
- Returns null when entity not found

### RefreshTokenRepository

Implements `IRefreshTokenRepository` with token rotation support.

```csharp
public class RefreshTokenRepository : IRefreshTokenRepository
{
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
    // ... other methods
}
```

## Services

### PasswordHasher

Implements `IPasswordHasher` using BCrypt.

```csharp
public class PasswordHasher : IPasswordHasher
{
    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, BCrypt.Net.BCrypt.GenerateSalt(12));
    }

    public bool VerifyPassword(string password, string hashedPassword)
    {
        return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
    }
}
```

**BCrypt Benefits:**
- Adaptive hashing (work factor increases with time)
- Built-in salt generation
- Slow by design (prevents brute force attacks)
- Work factor of 12 is a good balance (2^12 = 4096 iterations)

### JwtTokenService

Implements `IJwtTokenService` for JWT token generation and validation.

```csharp
public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;
    private readonly JwtSecurityTokenHandler _tokenHandler;

    public string GenerateAccessToken(IEnumerable<Claim> claims)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret is not configured")));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(15),
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"],
            SigningCredentials = credentials
        };

        var token = _tokenHandler.CreateToken(tokenDescriptor);
        return _tokenHandler.WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        // Validates token and extracts claims
        // Note: ValidateLifetime = false to allow expired tokens
    }
}
```

**JWT Token Structure:**
1. **Header**: Algorithm and token type
2. **Payload**: Claims (user data)
3. **Signature**: HMAC SHA256 of header + payload + secret

**Claims Included:**
- `NameIdentifier`: User ID
- `Name`: Username
- `Email`: User email
- `Role`: User role

## Dependency Injection

All infrastructure services are registered in `Program.cs`:

```csharp
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
```

**Service Lifetimes:**
- **Scoped**: One instance per HTTP request (recommended for repositories)
- **Singleton**: One instance for the application lifetime
- **Transient**: New instance every time

## Database Configuration

### SQLite (Default)

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Data Source=jwtauth.db"));
```

### SQL Server

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

## Next Steps

- [Application Layer](05-Application-Layer.md) - Business logic and DTOs
- [API Layer](06-API-Layer.md) - Controllers and middleware

