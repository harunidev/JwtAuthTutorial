# API Layer

The API Layer is the presentation layer that handles HTTP requests and responses. It contains controllers, middleware, and application configuration.

## Controllers

### AuthController

Handles authentication-related endpoints.

```csharp
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
}
```

#### Register Endpoint

```csharp
[HttpPost("register")]
public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
{
    try
    {
        var response = await _authService.RegisterAsync(request);
        return Ok(response);
    }
    catch (InvalidOperationException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
}
```

#### Login Endpoint

```csharp
[HttpPost("login")]
public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
{
    try
    {
        var response = await _authService.LoginAsync(request);
        return Ok(response);
    }
    catch (UnauthorizedAccessException ex)
    {
        return Unauthorized(new { message = ex.Message });
    }
}
```

#### Refresh Token Endpoint

```csharp
[HttpPost("refresh")]
public async Task<ActionResult<AuthResponse>> RefreshToken([FromBody] RefreshTokenRequest request)
{
    try
    {
        var response = await _authService.RefreshTokenAsync(request);
        return Ok(response);
    }
    catch (UnauthorizedAccessException ex)
    {
        return Unauthorized(new { message = ex.Message });
    }
}
```

#### Logout Endpoint

```csharp
[HttpPost("logout")]
[Authorize]
public async Task<ActionResult> Logout()
{
    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
    await _authService.LogoutAsync(userId);
    return Ok(new { message = "Logged out successfully" });
}
```

**Key Points:**
- `[Authorize]`: Requires valid JWT token
- `User.FindFirstValue(ClaimTypes.NameIdentifier)`: Extracts user ID from token claims

### UsersController

Handles user-related endpoints.

```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize] // All endpoints require authentication
public class UsersController : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        // ... get user and return
    }

    [HttpGet]
    [Authorize(Policy = "AdminOnly")] // Requires Admin role
    public async Task<ActionResult<List<UserDto>>> GetAllUsers()
    {
        // ... get all users
    }
}
```

## Middleware

### ExceptionHandlingMiddleware

Global exception handling middleware that catches all unhandled exceptions.

```csharp
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError;
        var result = string.Empty;

        switch (exception)
        {
            case UnauthorizedAccessException:
                code = HttpStatusCode.Unauthorized;
                break;
            case InvalidOperationException:
                code = HttpStatusCode.BadRequest;
                break;
            // ... other exception types
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;
        return context.Response.WriteAsync(result);
    }
}
```

**Usage in Program.cs:**
```csharp
app.UseMiddleware<ExceptionHandlingMiddleware>();
```

## Program.cs Configuration

### JWT Authentication Setup

```csharp
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        ClockSkew = TimeSpan.Zero // Remove delay of token when expire
    };
});
```

**Token Validation Parameters:**
- `ValidateIssuer`: Ensures token was issued by our server
- `ValidateAudience`: Ensures token is intended for our API
- `ValidateLifetime`: Checks token expiration
- `ValidateIssuerSigningKey`: Verifies token signature
- `ClockSkew`: Time tolerance for expiration (set to zero for strict validation)

### Authorization Setup

```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => 
        policy.Requirements.Add(new AdminOnlyRequirement()));
});

builder.Services.AddScoped<IAuthorizationHandler, AdminOnlyHandler>();
```

### Swagger Configuration

```csharp
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { /* ... */ });

    // Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
```

## Middleware Pipeline

The order of middleware matters:

```csharp
app.UseMiddleware<ExceptionHandlingMiddleware>(); // 1. Exception handling first
app.UseHttpsRedirection();                        // 2. HTTPS redirect
app.UseCors("AllowAll");                          // 3. CORS
app.UseAuthentication();                          // 4. Authentication (must come before Authorization)
app.UseAuthorization();                           // 5. Authorization
app.MapControllers();                             // 6. Route to controllers
```

## HTTP Status Codes

- `200 OK`: Successful request
- `400 Bad Request`: Invalid input (validation errors)
- `401 Unauthorized`: Authentication required or failed
- `403 Forbidden`: Authenticated but not authorized (wrong role)
- `404 Not Found`: Resource not found
- `500 Internal Server Error`: Server error

## Next Steps

- [JWT Implementation](07-JWT-Implementation.md) - Deep dive into JWT tokens
- [Authorization](08-Authorization.md) - Role and policy-based authorization

