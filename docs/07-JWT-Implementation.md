# JWT Implementation Deep Dive

This document explains the JWT implementation in detail, including token generation, validation, and security considerations.

## JWT Token Structure

A JWT consists of three Base64Url-encoded parts separated by dots:

```
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiaWF0IjoxNTE2MjM5MDIyfQ.SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c
```

### 1. Header

```json
{
  "alg": "HS256",
  "typ": "JWT"
}
```

- `alg`: Signing algorithm (HMAC SHA256)
- `typ`: Token type (JWT)

### 2. Payload (Claims)

```json
{
  "sub": "1234567890",
  "name": "John Doe",
  "email": "john@example.com",
  "role": "Admin",
  "iat": 1516239022,
  "exp": 1516242622
}
```

**Standard Claims:**
- `sub` (Subject): User ID
- `iat` (Issued At): Token creation time
- `exp` (Expiration): Token expiration time

**Custom Claims:**
- `name`: Username
- `email`: User email
- `role`: User role

### 3. Signature

```
HMACSHA256(
  base64UrlEncode(header) + "." + base64UrlEncode(payload),
  secret
)
```

The signature ensures:
- Token hasn't been tampered with
- Token was issued by our server (knows the secret)

## Token Generation

### Access Token Generation

```csharp
public string GenerateAccessToken(IEnumerable<Claim> claims)
{
    // 1. Create signing key from secret
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    // 2. Create token descriptor
    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(claims),
        Expires = DateTime.UtcNow.AddMinutes(15),
        Issuer = "JwtAuthTutorial",
        Audience = "JwtAuthTutorial",
        SigningCredentials = credentials
    };

    // 3. Generate token
    var token = _tokenHandler.CreateToken(tokenDescriptor);
    return _tokenHandler.WriteToken(token);
}
```

**Key Points:**
- **Expiration**: Short-lived (15 minutes)
- **Issuer/Audience**: Identifies who issued and who should accept the token
- **Signing**: Uses HMAC SHA256 with a secret key

### Refresh Token Generation

```csharp
public string GenerateRefreshToken()
{
    var randomNumber = new byte[64];
    using var rng = RandomNumberGenerator.Create();
    rng.GetBytes(randomNumber);
    return Convert.ToBase64String(randomNumber);
}
```

**Key Points:**
- **Cryptographically random**: Uses `RandomNumberGenerator` (secure)
- **Length**: 64 bytes = 512 bits of entropy
- **Storage**: Stored in database (can be revoked)

## Token Validation

### Access Token Validation

When a request includes a JWT token:

1. **Extract Token**: From `Authorization: Bearer <token>` header
2. **Decode Header**: Verify algorithm is HS256
3. **Verify Signature**: Recalculate signature and compare
4. **Validate Claims**:
   - `iss` (Issuer) matches expected issuer
   - `aud` (Audience) matches expected audience
   - `exp` (Expiration) is in the future
5. **Extract Claims**: User ID, role, etc.

```csharp
options.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuer = true,
    ValidateAudience = true,
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true,
    ValidIssuer = "JwtAuthTutorial",
    ValidAudience = "JwtAuthTutorial",
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
    ClockSkew = TimeSpan.Zero
};
```

### Refresh Token Validation

Refresh tokens are validated differently:

1. **Database Lookup**: Token must exist in database
2. **Check Status**: `IsActive` must be true
   - Not revoked (`IsRevoked == false`)
   - Not used (`IsUsed == false`)
   - Not expired (`ExpiresAt > DateTime.UtcNow`)
3. **Token Rotation**: Old token is revoked, new token is issued

## Token Claims

### Standard Claims

```csharp
new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())  // "sub"
new Claim(ClaimTypes.Name, user.Username)                 // "name"
new Claim(ClaimTypes.Email, user.Email)                   // "email"
new Claim(ClaimTypes.Role, user.Role)                     // "role"
```

### Accessing Claims in Controllers

```csharp
[Authorize]
public IActionResult GetCurrentUser()
{
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    var username = User.FindFirstValue(ClaimTypes.Name);
    var role = User.FindFirstValue(ClaimTypes.Role);
    
    // ...
}
```

## Token Lifecycle

### 1. Login Flow

```
User Login
  ↓
Server validates credentials
  ↓
Server generates:
  - Access Token (15 min)
  - Refresh Token (7 days, stored in DB)
  ↓
Client stores both tokens
```

### 2. API Request Flow

```
Client sends request with Access Token
  ↓
Server validates token:
  - Signature valid?
  - Not expired?
  - Issuer/Audience correct?
  ↓
Server extracts claims
  ↓
Server processes request
```

### 3. Token Refresh Flow

```
Access Token expires
  ↓
Client sends Refresh Token
  ↓
Server validates Refresh Token:
  - Exists in DB?
  - Is active?
  ↓
Server revokes old Refresh Token
  ↓
Server generates new tokens:
  - New Access Token
  - New Refresh Token
  ↓
Client updates stored tokens
```

### 4. Logout Flow

```
User logs out
  ↓
Client sends logout request
  ↓
Server revokes all Refresh Tokens for user
  ↓
Access Token remains valid until expiration
  (stateless - cannot revoke immediately)
```

## Security Considerations

### 1. Secret Key

**❌ Bad:**
```json
{
  "Jwt": {
    "Secret": "secret123"
  }
}
```

**✅ Good:**
```json
{
  "Jwt": {
    "Secret": "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLong!"
  }
}
```

**Best Practice**: Use environment variables or Azure Key Vault in production.

### 2. Token Storage

**❌ Bad:**
- localStorage (vulnerable to XSS)
- Session storage (vulnerable to XSS)

**✅ Good:**
- httpOnly cookies (protected from XSS)
- Memory (for SPAs)

### 3. Token Expiration

- **Access Token**: Short (15 minutes or less)
- **Refresh Token**: Longer (7 days), but revocable

### 4. Token Rotation

Always rotate refresh tokens to prevent reuse attacks:

```csharp
// Old token is revoked
await _refreshTokenRepository.RevokeTokenAsync(oldToken, reason: "Replaced by new token");

// New token is issued
var newRefreshToken = await _refreshTokenRepository.CreateAsync(newToken);
```

### 5. HTTPS Only

Always use HTTPS in production to prevent token interception.

## Debugging JWT Tokens

### Decode Token (without verification)

Visit [jwt.io](https://jwt.io) to decode and inspect tokens.

### Common Issues

1. **Token Expired**: Check `exp` claim
2. **Invalid Signature**: Verify secret key matches
3. **Wrong Issuer/Audience**: Check configuration
4. **Missing Claims**: Verify claims are included during generation

## Next Steps

- [Authorization](08-Authorization.md) - Role and policy-based authorization
- [Testing](09-Testing.md) - Testing the API

