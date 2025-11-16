# Testing the API

This guide covers testing the JWT Authentication API using Swagger UI and other tools.

## Using Swagger UI

### 1. Start the API

```bash
cd src/JwtAuthTutorial.Api
dotnet run
```

Navigate to `http://localhost:5000` (or the URL shown in the console).

### 2. Register a User

1. Find the `POST /api/auth/register` endpoint
2. Click "Try it out"
3. Enter request body:
```json
{
  "username": "john_doe",
  "email": "john@example.com",
  "password": "SecurePassword123!"
}
```
4. Click "Execute"
5. Copy the `accessToken` and `refreshToken` from the response

### 3. Authorize in Swagger

1. Click the "Authorize" button (🔒) at the top right
2. In the "Value" field, enter: `Bearer <your_access_token>`
   - Example: `Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...`
3. Click "Authorize"
4. Click "Close"

### 4. Test Protected Endpoints

1. Try `GET /api/users/me`
2. Click "Try it out" → "Execute"
3. You should receive your user profile

### 5. Test Admin Endpoint

1. Register a user with Admin role (requires code modification or seed data)
2. Login with that user
3. Authorize with the admin's access token
4. Try `GET /api/users`
5. Should return list of users

### 6. Test Token Refresh

1. Use `POST /api/auth/refresh`
2. Enter request body:
```json
{
  "refreshToken": "<your_refresh_token>"
}
```
3. Execute
4. You'll receive new `accessToken` and `refreshToken`
5. The old refresh token is now invalid (token rotation)

### 7. Test Logout

1. Authorize with a valid token
2. Call `POST /api/auth/logout`
3. Try to refresh the token - it should fail (token was revoked)

## Using Postman

### 1. Register User

**Request:**
```
POST http://localhost:5000/api/auth/register
Content-Type: application/json

{
  "username": "john_doe",
  "email": "john@example.com",
  "password": "SecurePassword123!"
}
```

**Response:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "abc123...",
  "expiresAt": "2024-01-01T12:15:00Z",
  "user": {
    "id": 1,
    "username": "john_doe",
    "email": "john@example.com",
    "role": "User",
    "createdAt": "2024-01-01T12:00:00Z"
  }
}
```

### 2. Login

**Request:**
```
POST http://localhost:5000/api/auth/login
Content-Type: application/json

{
  "email": "john@example.com",
  "password": "SecurePassword123!"
}
```

### 3. Access Protected Endpoint

**Request:**
```
GET http://localhost:5000/api/users/me
Authorization: Bearer <access_token>
```

**Response:**
```json
{
  "id": 1,
  "username": "john_doe",
  "email": "john@example.com",
  "role": "User",
  "createdAt": "2024-01-01T12:00:00Z"
}
```

### 4. Refresh Token

**Request:**
```
POST http://localhost:5000/api/auth/refresh
Content-Type: application/json

{
  "refreshToken": "<refresh_token>"
}
```

### 5. Logout

**Request:**
```
POST http://localhost:5000/api/auth/logout
Authorization: Bearer <access_token>
```

## Using cURL

### Register

```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "username": "john_doe",
    "email": "john@example.com",
    "password": "SecurePassword123!"
  }'
```

### Login

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john@example.com",
    "password": "SecurePassword123!"
  }'
```

### Access Protected Endpoint

```bash
curl -X GET http://localhost:5000/api/users/me \
  -H "Authorization: Bearer <access_token>"
```

### Refresh Token

```bash
curl -X POST http://localhost:5000/api/auth/refresh \
  -H "Content-Type: application/json" \
  -d '{
    "refreshToken": "<refresh_token>"
  }'
```

## Testing Scenarios

### 1. Invalid Credentials

**Request:**
```json
POST /api/auth/login
{
  "email": "wrong@example.com",
  "password": "wrongpassword"
}
```

**Expected:** `401 Unauthorized`

### 2. Expired Token

1. Wait 15+ minutes (or modify expiration in appsettings.json)
2. Try to access protected endpoint
3. **Expected:** `401 Unauthorized`

### 3. Invalid Token

**Request:**
```
GET /api/users/me
Authorization: Bearer invalid_token_here
```

**Expected:** `401 Unauthorized`

### 4. Missing Token

**Request:**
```
GET /api/users/me
(no Authorization header)
```

**Expected:** `401 Unauthorized`

### 5. Wrong Role

1. Login as regular user
2. Try to access admin endpoint
3. **Expected:** `403 Forbidden`

### 6. Token Rotation

1. Use refresh token to get new tokens
2. Try to use the old refresh token again
3. **Expected:** `401 Unauthorized` (old token was revoked)

### 7. Duplicate Registration

**Request:**
```json
POST /api/auth/register
{
  "username": "john_doe",
  "email": "john@example.com",  // Already exists
  "password": "Password123!"
}
```

**Expected:** `400 Bad Request` with message "Email is already registered."

## Creating Test Data

### Seed Admin User

Add this to `Program.cs` after database creation:

```csharp
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.EnsureCreated();

    // Seed admin user
    if (!dbContext.Users.Any(u => u.Email == "admin@example.com"))
    {
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var adminUser = new User
        {
            Username = "admin",
            Email = "admin@example.com",
            PasswordHash = passwordHasher.HashPassword("Admin123!"),
            Role = "Admin"
        };
        dbContext.Users.Add(adminUser);
        dbContext.SaveChanges();
    }
}
```

## Debugging Tips

### 1. Check Token Claims

Visit [jwt.io](https://jwt.io) and paste your access token to decode it.

### 2. Check Database

```bash
# SQLite
sqlite3 jwtauth.db
.tables
SELECT * FROM Users;
SELECT * FROM RefreshTokens;
```

### 3. Enable Detailed Logging

In `appsettings.Development.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information"
    }
  }
}
```

### 4. Common Issues

- **401 Unauthorized**: Check token expiration, secret key, issuer/audience
- **403 Forbidden**: Check user role, authorization policy
- **400 Bad Request**: Check request body format, validation errors

## Next Steps

- Review the [README.md](../README.md) for project overview
- Explore the code to understand implementation details
- Extend the API with additional features

