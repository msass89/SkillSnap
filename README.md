# SkillSnap

SkillSnap is a portfolio app created as part of the Microsoft Full-Stack Developer Certification. Create an account, build a profile, and showcase your bio, skills, and projects. Browse profiles to discover what other members are working on.

## Features

- Register and log in with an account
- Create and update a profile with a bio and profile picture
- Add and remove skills and projects
- Browse member profiles
- JWT-based authentication and role-based authorization
- Automatic JWT renewal

## Technologies

- .NET 10
- Blazor WebAssembly
- ASP.NET Core Web API
- ASP.NET Core Identity
- Entity Framework Core
- SQLite
- Telerik UI for Blazor
- Blazored LocalStorage

## How to run the application on your local machine

### 1. Prerequisites

- .NET 10 SDK
- Entity Framework Core CLI tool for applying database migrations

If you do not have the EF Core CLI tool installed:

```bash
dotnet tool install --global dotnet-ef
```

### 2. Clone the repository

```bash
git clone https://github.com/msass89/SkillSnap.git
```

### 3. Restore packages

```bash
cd SkillSnap
dotnet restore SkillSnap.Server/SkillSnap.Server.csproj
dotnet restore SkillSnap.Client/SkillSnap.Client.csproj
```

### 4. Configure the application

Please provide the Jwt configurations in the `SkillSnap.Server/appsettings.json` file:

```json
{
  "Jwt": {
    "Issuer": "...",
    "Audience": "...",
    "Key": "..."
  }
}
```

Alternatively it's recommended to set the JWT key by setting a user secret or an environment variable.

### 5. Apply database migrations

Run this from the repository root:

```bash
dotnet ef database update --project SkillSnap.Server/SkillSnap.Server.csproj --startup-project SkillSnap.Server/SkillSnap.Server.csproj
```

### 6. Start the application

Start the API and client in separate terminals from the repository root. 

```bash
dotnet run --project SkillSnap.Server/SkillSnap.Server.csproj
```

```bash
dotnet run --project SkillSnap.Client/SkillSnap.Client.csproj
```

## Authentication and authorization

After registration and login, the client stores the JWT and refresh token locally; when the JWT is within two minutes of expiring, the HTTP interceptor sends both to the API, which validates the refresh token and returns a new JWT and rotated refresh token.

## Project structure

```text
SkillSnap.Client/
  Components/       Blazor pages, layouts, and UI components
  Services/         API client services
  AuthProviders/    Authentication state and JWT handling
  wwwroot/          Client static assets

SkillSnap.Server/
  Controllers/      Authentication, profile, skill, and project API
  Data/             EF Core context and role seeding
  Migrations/       Entity Framework Core migrations
  Models/           Server-side entities

SkillSnap.Shared/
  DTOs/             Data transfer objects shared by client and server
```

## License

MIT License. Copyright (c) 2026 Maike Saß.
