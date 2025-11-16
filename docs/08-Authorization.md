# Authorization

Authorization determines what an authenticated user is allowed to do. This tutorial covers both role-based and policy-based authorization.

## Role-Based Authorization

Role-based authorization checks if a user has a specific role.

### Using [Authorize] Attribute

```csharp
[Authorize(Roles = "Admin")]
public IActionResult AdminOnlyEndpoint()
{
    return Ok("Admin access granted");
}
```

### Multiple Roles

```csharp
[Authorize(Roles = "Admin,Manager")]
public IActionResult AdminOrManagerEndpoint()
{
    return Ok("Admin or Manager access granted");
}
```

### Controller-Level Authorization

```csharp
[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    // All endpoints require Admin role
}
```

## Policy-Based Authorization

Policy-based authorization is more flexible and allows custom logic.

### 1. Define Requirement

```csharp
public class AdminOnlyRequirement : IAuthorizationRequirement
{
    // Can include additional properties if needed
}
```

### 2. Create Handler

```csharp
public class AdminOnlyHandler : AuthorizationHandler<AdminOnlyRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        AdminOnlyRequirement requirement)
    {
        var roleClaim = context.User.FindFirst(ClaimTypes.Role);

        if (roleClaim != null && roleClaim.Value == "Admin")
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail();
        }

        return Task.CompletedTask;
    }
}
```

**Key Points:**
- `context.Succeed(requirement)`: User meets the requirement
- `context.Fail()`: User does not meet the requirement
- Can access `context.User` to check claims, roles, etc.

### 3. Register Policy

```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => 
        policy.Requirements.Add(new AdminOnlyRequirement()));
});

builder.Services.AddScoped<IAuthorizationHandler, AdminOnlyHandler>();
```

### 4. Use Policy

```csharp
[Authorize(Policy = "AdminOnly")]
public IActionResult AdminOnlyEndpoint()
{
    return Ok("Admin access granted");
}
```

## Advanced Policy Examples

### Age Requirement Policy

```csharp
public class MinimumAgeRequirement : IAuthorizationRequirement
{
    public int MinimumAge { get; }

    public MinimumAgeRequirement(int minimumAge)
    {
        MinimumAge = minimumAge;
    }
}

public class MinimumAgeHandler : AuthorizationHandler<MinimumAgeRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        MinimumAgeRequirement requirement)
    {
        var dateOfBirthClaim = context.User.FindFirst("DateOfBirth");
        if (dateOfBirthClaim != null)
        {
            var dateOfBirth = DateTime.Parse(dateOfBirthClaim.Value);
            var age = DateTime.Today.Year - dateOfBirth.Year;
            
            if (age >= requirement.MinimumAge)
            {
                context.Succeed(requirement);
            }
        }

        return Task.CompletedTask;
    }
}
```

### Resource-Based Authorization

Check if user owns the resource:

```csharp
[Authorize]
public async Task<IActionResult> UpdateUser(int id, UpdateUserRequest request)
{
    var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
    
    // User can only update their own profile, unless they're an admin
    if (id != currentUserId && !User.IsInRole("Admin"))
    {
        return Forbid();
    }

    // Update user...
}
```

## Authorization in Controllers

### Check User Claims

```csharp
[Authorize]
public IActionResult GetProfile()
{
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    var username = User.FindFirstValue(ClaimTypes.Name);
    var email = User.FindFirstValue(ClaimTypes.Email);
    var role = User.FindFirstValue(ClaimTypes.Role);
    
    return Ok(new { userId, username, email, role });
}
```

### Check Roles

```csharp
if (User.IsInRole("Admin"))
{
    // Admin-only logic
}
```

### Multiple Role Check

```csharp
if (User.IsInRole("Admin") || User.IsInRole("Manager"))
{
    // Admin or Manager logic
}
```

## HTTP Status Codes

- **401 Unauthorized**: Not authenticated (no token or invalid token)
- **403 Forbidden**: Authenticated but not authorized (wrong role/policy)

## Authorization vs Authentication

- **Authentication**: "Who are you?" (login, verify identity)
- **Authorization**: "What are you allowed to do?" (check permissions, roles)

## Best Practices

1. **Principle of Least Privilege**: Grant minimum necessary permissions
2. **Fail Securely**: Default to deny access
3. **Centralize Authorization Logic**: Use policies and handlers
4. **Log Authorization Failures**: Monitor for security issues
5. **Test Authorization**: Ensure all endpoints are properly protected

## Example: Complete Authorization Flow

```csharp
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    // Public endpoint - no authorization required
    [HttpGet("public")]
    public IActionResult GetPublicProducts()
    {
        return Ok("Public products");
    }

    // Requires authentication (any logged-in user)
    [HttpGet("protected")]
    [Authorize]
    public IActionResult GetProtectedProducts()
    {
        return Ok("Protected products");
    }

    // Requires Admin role
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult CreateProduct([FromBody] CreateProductRequest request)
    {
        return Ok("Product created");
    }

    // Requires custom policy
    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public IActionResult DeleteProduct(int id)
    {
        return Ok("Product deleted");
    }

    // Resource-based authorization
    [HttpPut("{id}")]
    [Authorize]
    public IActionResult UpdateProduct(int id, [FromBody] UpdateProductRequest request)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var isAdmin = User.IsInRole("Admin");

        // Only owner or admin can update
        if (!isOwner && !isAdmin)
        {
            return Forbid();
        }

        return Ok("Product updated");
    }
}
```

## Next Steps

- [Testing](09-Testing.md) - Testing the API with Swagger and Postman

