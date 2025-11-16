# Project Setup

## Creating the Solution Structure

This tutorial uses a **layered architecture** (also known as Clean Architecture or Onion Architecture) to separate concerns and improve maintainability.

### Solution Structure

```
JwtAuthTutorial/
├── src/
│   ├── JwtAuthTutorial.Api/          # Presentation Layer
│   ├── JwtAuthTutorial.Application/   # Business Logic Layer
│   ├── JwtAuthTutorial.Domain/        # Core Domain Layer
│   └── JwtAuthTutorial.Infrastructure/# Data Access Layer
└── JwtAuthTutorial.sln               # Solution File
```

## Layer Responsibilities

### 1. Domain Layer
- **Purpose**: Core business entities and interfaces
- **Contains**: Entities, Value Objects, Domain Interfaces, Enums
- **Dependencies**: None (pure C#)

### 2. Application Layer
- **Purpose**: Business logic and use cases
- **Contains**: DTOs, Services, Application Interfaces
- **Dependencies**: Domain Layer

### 3. Infrastructure Layer
- **Purpose**: External concerns (database, external services)
- **Contains**: DbContext, Repositories, External Service Implementations
- **Dependencies**: Domain Layer, Application Layer

### 4. API Layer
- **Purpose**: HTTP endpoints and configuration
- **Contains**: Controllers, Middleware, Program.cs, appsettings.json
- **Dependencies**: All other layers

## Creating Projects

### Step 1: Create Solution

```bash
dotnet new sln -n JwtAuthTutorial
```

### Step 2: Create Projects

```bash
# Domain Layer (Class Library)
dotnet new classlib -n JwtAuthTutorial.Domain -o src/JwtAuthTutorial.Domain

# Application Layer (Class Library)
dotnet new classlib -n JwtAuthTutorial.Application -o src/JwtAuthTutorial.Application

# Infrastructure Layer (Class Library)
dotnet new classlib -n JwtAuthTutorial.Infrastructure -o src/JwtAuthTutorial.Infrastructure

# API Layer (Web API)
dotnet new webapi -n JwtAuthTutorial.Api -o src/JwtAuthTutorial.Api
```

### Step 3: Add Projects to Solution

```bash
dotnet sln add src/JwtAuthTutorial.Domain/JwtAuthTutorial.Domain.csproj
dotnet sln add src/JwtAuthTutorial.Application/JwtAuthTutorial.Application.csproj
dotnet sln add src/JwtAuthTutorial.Infrastructure/JwtAuthTutorial.Infrastructure.csproj
dotnet sln add src/JwtAuthTutorial.Api/JwtAuthTutorial.Api.csproj
```

### Step 4: Add Project References

```bash
# Application references Domain
dotnet add src/JwtAuthTutorial.Application/JwtAuthTutorial.Application.csproj reference src/JwtAuthTutorial.Domain/JwtAuthTutorial.Domain.csproj

# Infrastructure references Domain and Application
dotnet add src/JwtAuthTutorial.Infrastructure/JwtAuthTutorial.Infrastructure.csproj reference src/JwtAuthTutorial.Domain/JwtAuthTutorial.Domain.csproj
dotnet add src/JwtAuthTutorial.Infrastructure/JwtAuthTutorial.Infrastructure.csproj reference src/JwtAuthTutorial.Application/JwtAuthTutorial.Application.csproj

# API references Application and Infrastructure
dotnet add src/JwtAuthTutorial.Api/JwtAuthTutorial.Api.csproj reference src/JwtAuthTutorial.Application/JwtAuthTutorial.Application.csproj
dotnet add src/JwtAuthTutorial.Api/JwtAuthTutorial.Api.csproj reference src/JwtAuthTutorial.Infrastructure/JwtAuthTutorial.Infrastructure.csproj
```

## Required NuGet Packages

### Domain Layer
- None (pure C#)

### Application Layer
- None (only Domain reference)

### Infrastructure Layer
```bash
dotnet add src/JwtAuthTutorial.Infrastructure/JwtAuthTutorial.Infrastructure.csproj package BCrypt.Net-Next
dotnet add src/JwtAuthTutorial.Infrastructure/JwtAuthTutorial.Infrastructure.csproj package Microsoft.EntityFrameworkCore
dotnet add src/JwtAuthTutorial.Infrastructure/JwtAuthTutorial.Infrastructure.csproj package Microsoft.EntityFrameworkCore.Sqlite
dotnet add src/JwtAuthTutorial.Infrastructure/JwtAuthTutorial.Infrastructure.csproj package Microsoft.EntityFrameworkCore.Design
dotnet add src/JwtAuthTutorial.Infrastructure/JwtAuthTutorial.Infrastructure.csproj package System.IdentityModel.Tokens.Jwt
```

### API Layer
```bash
dotnet add src/JwtAuthTutorial.Api/JwtAuthTutorial.Api.csproj package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add src/JwtAuthTutorial.Api/JwtAuthTutorial.Api.csproj package Swashbuckle.AspNetCore
```

## Project File Configuration

### Domain Layer (.csproj)
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
```

### Application Layer (.csproj)
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="..\JwtAuthTutorial.Domain\JwtAuthTutorial.Domain.csproj" />
  </ItemGroup>
</Project>
```

### Infrastructure Layer (.csproj)
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.0" />
    <PackageReference Include="System.IdentityModel.Tokens.Jwt" Version="7.0.3" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\JwtAuthTutorial.Domain\JwtAuthTutorial.Domain.csproj" />
    <ProjectReference Include="..\JwtAuthTutorial.Application\JwtAuthTutorial.Application.csproj" />
  </ItemGroup>
</Project>
```

### API Layer (.csproj)
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.0" />
    <PackageReference Include="Swashbuckle.AspNetCore" Version="6.5.0" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\JwtAuthTutorial.Application\JwtAuthTutorial.Application.csproj" />
    <ProjectReference Include="..\JwtAuthTutorial.Infrastructure\JwtAuthTutorial.Infrastructure.csproj" />
  </ItemGroup>
</Project>
```

## Verify Setup

```bash
# Restore packages
dotnet restore

# Build solution
dotnet build

# Run API
cd src/JwtAuthTutorial.Api
dotnet run
```

## Next Steps

- [Domain Layer](03-Domain-Layer.md) - Create entities and interfaces
- [Infrastructure Layer](04-Infrastructure-Layer.md) - Set up database and services

