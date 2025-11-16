# Quick Start Guide

Get up and running with the JWT Authentication Tutorial in 5 minutes!

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed
- A code editor (Visual Studio, VS Code, or Rider)

## Step 1: Clone and Restore

```bash
# Navigate to project directory
cd JwtAuthTutorial

# Restore NuGet packages
dotnet restore
```

## Step 2: Build the Solution

```bash
# Build all projects
dotnet build
```

## Step 3: Run the API

```bash
# Navigate to API project
cd src/JwtAuthTutorial.Api

# Run the application
dotnet run
```

The API will start at:
- **HTTP**: `http://localhost:5000`
- **HTTPS**: `https://localhost:5001`
- **Swagger UI**: `http://localhost:5000` (root URL)

## Step 4: Test the API

### Option A: Using Swagger UI

1. Open `http://localhost:5000` in your browser
2. You'll see the Swagger UI with all available endpoints

### Option B: Using cURL or Postman

See [Testing Guide](09-Testing.md) for detailed examples.

## Step 5: Register Your First User

### Using Swagger:

1. Find `POST /api/auth/register`
2. Click "Try it out"
3. Enter:
```json
{
  "username": "testuser",
  "email": "test@example.com",
  "password": "Test123!"
}
```
4. Click "Execute"
5. Copy the `accessToken` from the response

## Step 6: Authorize and Test Protected Endpoints

1. Click the "Authorize" button (🔒) at the top
2. Enter: `Bearer <your_access_token>`
3. Click "Authorize" and "Close"
4. Try `GET /api/users/me` - it should return your user profile!

## What's Next?

- Read the [Introduction](01-Introduction.md) to understand JWT concepts
- Follow the [tutorials](02-Project-Setup.md) to learn how everything works
- Explore the code to see the implementation details

## Troubleshooting

### Port Already in Use

If port 5000 is already in use, modify `Properties/launchSettings.json`:

```json
{
  "applicationUrl": "http://localhost:5001"
}
```

### Database Issues

The SQLite database (`jwtauth.db`) is created automatically on first run. If you encounter issues:

```bash
# Delete the database file
rm jwtauth.db

# Run again - it will recreate
dotnet run
```

### Build Errors

```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

## Need Help?

- Check the [README.md](../README.md) for detailed documentation
- Review the [tutorials](02-Project-Setup.md) for step-by-step guides
- Open an issue on GitHub if you encounter problems

---

**Happy Learning! 🚀**

