# JWT Authentication Tutorial - .NET 8 Web API

A comprehensive tutorial project demonstrating JWT Authentication with Refresh Tokens and Role-Based Authorization using C# and .NET 8 Web API.

## 🎯 Features

- ✅ **JWT Access Tokens** - Secure token-based authentication
- ✅ **Refresh Tokens** - Long-lived tokens with rotation for enhanced security
- ✅ **Password Hashing** - BCrypt for secure password storage
- ✅ **Role-Based Authorization** - Admin and User roles
- ✅ **Policy-Based Authorization** - Custom authorization handlers
- ✅ **Layered Architecture** - Clean separation of concerns (Api, Application, Domain, Infrastructure)
- ✅ **Entity Framework Core** - SQLite database with code-first migrations
- ✅ **Global Exception Handling** - Centralized error handling middleware
- ✅ **Swagger Integration** - Interactive API documentation with JWT support
- ✅ **Token Rotation** - Automatic refresh token rotation on use

## 📋 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022, VS Code, or Rider (optional)
- Basic knowledge of C# and REST APIs

## 🚀 Quick Start

### 1. Clone the Repository

```bash
git clone <repository-url>
cd JwtAuthTutorial
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Run the Application

```bash
cd src/JwtAuthTutorial.Api
dotnet run
```

The API will be available at:
- **HTTP**: `http://localhost:5000`
- **HTTPS**: `https://localhost:5001`
- **Swagger UI**: `http://localhost:5000` (root URL)

### 4. Test the API

Open Swagger UI in your browser and try the following:

1. **Register a new user**: `POST /api/auth/register`
2. **Login**: `POST /api/auth/login` (get access token and refresh token)
3. **Access protected endpoint**: `GET /api/users/me` (use "Authorize" button in Swagger)
4. **Refresh token**: `POST /api/auth/refresh`

## 📁 Project Structure

```
JwtAuthTutorial/
├── src/
│   ├── JwtAuthTutorial.Api/          # API Layer (Controllers, Middleware, Program.cs)
│   ├── JwtAuthTutorial.Application/   # Application Layer (DTOs, Services, Interfaces)
│   ├── JwtAuthTutorial.Domain/        # Domain Layer (Entities, Interfaces, Enums)
│   └── JwtAuthTutorial.Infrastructure/# Infrastructure Layer (DbContext, Repositories, Services)
├── docs/                              # Tutorial Documentation
└── README.md                          # This file
```

## 🏗️ Architecture Overview

### Layered Architecture

1. **Domain Layer** - Core business entities and interfaces
   - Entities: `User`, `RefreshToken`
   - Interfaces: `IUserRepository`, `IRefreshTokenRepository`, `IPasswordHasher`, `IJwtTokenService`
   - Enums: `Role`

2. **Infrastructure Layer** - Data access and external services
   - `ApplicationDbContext` - EF Core DbContext
   - Repositories - Data access implementations
   - Services - JWT token generation, password hashing

3. **Application Layer** - Business logic and DTOs
   - DTOs - Data transfer objects for API requests/responses
   - Services - Business logic (e.g., `AuthService`)
   - Interfaces - Service contracts

4. **API Layer** - Controllers, middleware, and configuration
   - Controllers - HTTP endpoints
   - Middleware - Exception handling
   - Authorization - Custom policies and handlers
   - `Program.cs` - Application configuration

## 🔐 How JWT Authentication Works

### 1. Registration/Login Flow

```
User → POST /api/auth/register or /api/auth/login
     → Server validates credentials
     → Server generates:
        - Access Token (short-lived, 15 minutes)
        - Refresh Token (long-lived, 7 days, stored in DB)
     → Client stores both tokens
```

### 2. Accessing Protected Resources

```
Client → GET /api/users/me
       → Includes: Authorization: Bearer <access_token>
       → Server validates token signature and expiration
       → Server extracts claims (userId, role, etc.)
       → Server returns protected data
```

### 3. Token Refresh Flow

```
Client → POST /api/auth/refresh
       → Sends refresh token
       → Server validates refresh token (checks DB)
       → Server revokes old refresh token (token rotation)
       → Server generates new access token + new refresh token
       → Client updates stored tokens
```

### 4. Logout Flow

```
Client → POST /api/auth/logout
       → Server revokes all refresh tokens for user
       → Access token remains valid until expiration (stateless)
```

## 🔑 Key Concepts

### Access Tokens
- **Purpose**: Authenticate API requests
- **Lifetime**: Short (15 minutes default)
- **Storage**: Client-side (memory, localStorage, etc.)
- **Contains**: User ID, username, email, role (as claims)
- **Validation**: Signature verification, expiration check

### Refresh Tokens
- **Purpose**: Obtain new access tokens without re-authentication
- **Lifetime**: Long (7 days default)
- **Storage**: Database (for revocation capability)
- **Security**: Rotated on each use (old token revoked, new token issued)
- **Revocation**: Can be revoked on logout or security breach

### Token Rotation
When a refresh token is used, the old token is immediately revoked and a new one is issued. This prevents token reuse attacks.

## 📚 API Endpoints

### Authentication Endpoints

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/register` | Register a new user | No |
| POST | `/api/auth/login` | Login and get tokens | No |
| POST | `/api/auth/refresh` | Refresh access token | No |
| POST | `/api/auth/logout` | Logout current device | Yes |
| POST | `/api/auth/logout-all` | Logout all devices | Yes |

### User Endpoints

| Method | Endpoint | Description | Auth Required | Role Required |
|--------|----------|-------------|---------------|---------------|
| GET | `/api/users/me` | Get current user profile | Yes | Any |
| GET | `/api/users` | Get all users | Yes | Admin |

## 🛡️ Authorization

### Role-Based Authorization

```csharp
[Authorize(Roles = "Admin")]
public IActionResult AdminOnlyEndpoint() { ... }
```

### Policy-Based Authorization

```csharp
[Authorize(Policy = "AdminOnly")]
public IActionResult AdminOnlyEndpoint() { ... }
```

The `AdminOnly` policy uses a custom authorization handler that checks the user's role claim.

## ⚙️ Configuration

### JWT Settings (appsettings.json)

```json
{
  "Jwt": {
    "Secret": "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLong!",
    "Issuer": "JwtAuthTutorial",
    "Audience": "JwtAuthTutorial",
    "AccessTokenExpirationMinutes": "15",
    "RefreshTokenExpirationDays": "7"
  }
}
```

**⚠️ Important**: In production, store the JWT secret in environment variables or a secure key management service (Azure Key Vault, AWS Secrets Manager, etc.).

### Database

The project uses SQLite by default. The database file (`jwtauth.db`) is created automatically on first run.

To use SQL Server instead:

1. Update `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=JwtAuthTutorial;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

2. Update `JwtAuthTutorial.Infrastructure.csproj`:
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
```

3. Update `Program.cs`:
```csharp
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
```

## 📖 Tutorial Documentation

Comprehensive step-by-step tutorials are available in the `/docs` folder:

- [01-Introduction.md](docs/01-Introduction.md) - Overview and concepts
- [02-Project-Setup.md](docs/02-Project-Setup.md) - Setting up the project structure
- [03-Domain-Layer.md](docs/03-Domain-Layer.md) - Creating domain entities and interfaces
- [04-Infrastructure-Layer.md](docs/04-Infrastructure-Layer.md) - Database and external services
- [05-Application-Layer.md](docs/05-Application-Layer.md) - Business logic and DTOs
- [06-API-Layer.md](docs/06-API-Layer.md) - Controllers and middleware
- [07-JWT-Implementation.md](docs/07-JWT-Implementation.md) - JWT token generation and validation
- [08-Authorization.md](docs/08-Authorization.md) - Role and policy-based authorization
- [09-Testing.md](docs/09-Testing.md) - Testing the API

## 🧪 Testing with Swagger

1. **Register a User**:
   ```json
   POST /api/auth/register
   {
     "username": "john_doe",
     "email": "john@example.com",
     "password": "SecurePassword123!"
   }
   ```

2. **Login**:
   ```json
   POST /api/auth/login
   {
     "email": "john@example.com",
     "password": "SecurePassword123!"
   }
   ```

3. **Authorize in Swagger**:
   - Click the "Authorize" button (🔒) at the top
   - Enter: `Bearer <your_access_token>`
   - Click "Authorize"

4. **Access Protected Endpoint**:
   - Try `GET /api/users/me`

5. **Refresh Token**:
   ```json
   POST /api/auth/refresh
   {
     "refreshToken": "<your_refresh_token>"
   }
   ```

## 🔒 Security Best Practices

1. **JWT Secret**: Use a strong, randomly generated secret (at least 32 characters)
2. **HTTPS**: Always use HTTPS in production
3. **Token Storage**: Store tokens securely (httpOnly cookies preferred over localStorage)
4. **Token Expiration**: Keep access tokens short-lived (15 minutes or less)
5. **Refresh Token Rotation**: Implement token rotation (already included)
6. **Token Revocation**: Revoke refresh tokens on logout (already included)
7. **Password Hashing**: Use BCrypt with appropriate work factor (already included)
8. **CORS**: Configure CORS properly for production
9. **Rate Limiting**: Implement rate limiting to prevent brute force attacks
10. **Input Validation**: Validate all user inputs (already included with Data Annotations)

## 🐛 Troubleshooting

### Database Issues

If you encounter database errors:
```bash
# Delete the database file and let it recreate
rm jwtauth.db
dotnet run
```

### JWT Token Issues

- Ensure the JWT secret in `appsettings.json` matches
- Check token expiration times
- Verify the token is being sent in the Authorization header: `Bearer <token>`

### Build Errors

```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

## 📝 License

This project is provided as-is for educational purposes.

## 🤝 Contributing

Contributions, issues, and feature requests are welcome!

## 📧 Support

For questions or issues, please open an issue on GitHub.

---

**Happy Coding! 🚀**

