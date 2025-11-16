# Application Layer

The Application Layer contains business logic, DTOs (Data Transfer Objects), and application services. It orchestrates domain entities and infrastructure services to fulfill use cases.

## DTOs (Data Transfer Objects)

DTOs are used to transfer data between layers and to/from the API.

### RegisterRequest

```csharp
public class RegisterRequest
{
    [Required]
    [MinLength(3)]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    [MaxLength(100)]
    public string Password { get; set; } = string.Empty;
}
```

**Validation Attributes:**
- `[Required]`: Field must be provided
- `[EmailAddress]`: Valid email format
- `[MinLength]` / `[MaxLength]`: String length constraints

### LoginRequest

```csharp
public class LoginRequest
{
    [Required]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
```

### AuthResponse

```csharp
public class AuthResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public UserDto User { get; set; } = null!;
}
```

### UserDto

```csharp
public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
```

**Note**: Never include `PasswordHash` in DTOs!

## Services

### IAuthService Interface

```csharp
public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, string role = "User");
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request);
    Task LogoutAsync(int userId);
    Task LogoutAllDevicesAsync(int userId);
}
```

### AuthService Implementation

#### RegisterAsync

```csharp
public async Task<AuthResponse> RegisterAsync(RegisterRequest request, string role = "User")
{
    // 1. Validate email uniqueness
    if (await _userRepository.ExistsByEmailAsync(request.Email))
    {
        throw new InvalidOperationException("Email is already registered.");
    }

    // 2. Validate username uniqueness
    if (await _userRepository.ExistsByUsernameAsync(request.Username))
    {
        throw new InvalidOperationException("Username is already taken.");
    }

    // 3. Create user with hashed password
    var user = new User
    {
        Username = request.Username,
        Email = request.Email,
        PasswordHash = _passwordHasher.HashPassword(request.Password),
        Role = role
    };

    user = await _userRepository.CreateAsync(user);

    // 4. Generate tokens
    var (accessToken, refreshToken, expiresAt) = await GenerateTokensAsync(user);

    return new AuthResponse
    {
        AccessToken = accessToken,
        RefreshToken = refreshToken,
        ExpiresAt = expiresAt,
        User = MapToUserDto(user)
    };
}
```

#### LoginAsync

```csharp
public async Task<AuthResponse> LoginAsync(LoginRequest request)
{
    // 1. Find user by email
    var user = await _userRepository.GetByEmailAsync(request.Email);
    if (user == null)
    {
        throw new UnauthorizedAccessException("Invalid email or password.");
    }

    // 2. Verify password
    if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
    {
        throw new UnauthorizedAccessException("Invalid email or password.");
    }

    // 3. Generate tokens
    var (accessToken, refreshToken, expiresAt) = await GenerateTokensAsync(user);

    return new AuthResponse
    {
        AccessToken = accessToken,
        RefreshToken = refreshToken,
        ExpiresAt = expiresAt,
        User = MapToUserDto(user)
    };
}
```

**Security Note**: Generic error message prevents user enumeration attacks.

#### RefreshTokenAsync

```csharp
public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request)
{
    // 1. Get refresh token from database
    var refreshToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);
    if (refreshToken == null || !refreshToken.IsActive)
    {
        throw new UnauthorizedAccessException("Invalid refresh token.");
    }

    // 2. Revoke old token (token rotation)
    await _refreshTokenRepository.RevokeTokenAsync(
        refreshToken,
        replacedByToken: null,
        reason: "Replaced by new token");

    // 3. Get user
    var user = refreshToken.User;
    if (user == null)
    {
        throw new InvalidOperationException("User not found for refresh token.");
    }

    // 4. Generate new tokens
    var (accessToken, newRefreshToken, expiresAt) = await GenerateTokensAsync(user);

    return new AuthResponse
    {
        AccessToken = accessToken,
        RefreshToken = newRefreshToken,
        ExpiresAt = expiresAt,
        User = MapToUserDto(user)
    };
}
```

**Token Rotation**: Old refresh token is revoked when a new one is issued. This prevents token reuse attacks.

#### GenerateTokensAsync (Private Helper)

```csharp
private async Task<(string AccessToken, string RefreshToken, DateTime ExpiresAt)> GenerateTokensAsync(User user)
{
    // 1. Create claims
    var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role)
    };

    // 2. Generate access token
    var accessToken = _jwtTokenService.GenerateAccessToken(claims);

    // 3. Generate refresh token
    var refreshTokenString = _jwtTokenService.GenerateRefreshToken();

    // 4. Calculate expiration
    var expiresAt = DateTime.UtcNow.AddMinutes(15);

    // 5. Save refresh token to database
    var refreshToken = new RefreshToken
    {
        Token = refreshTokenString,
        UserId = user.Id,
        ExpiresAt = DateTime.UtcNow.AddDays(7)
    };

    await _refreshTokenRepository.CreateAsync(refreshToken);

    return (accessToken, refreshTokenString, expiresAt);
}
```

## Error Handling

The service throws exceptions that are caught by the global exception handling middleware:

- `InvalidOperationException`: Business rule violations (e.g., duplicate email)
- `UnauthorizedAccessException`: Authentication failures

## Dependency Injection

```csharp
builder.Services.AddScoped<IAuthService, AuthService>();
```

## Next Steps

- [API Layer](06-API-Layer.md) - Controllers and HTTP endpoints
- [JWT Implementation](07-JWT-Implementation.md) - Deep dive into JWT

