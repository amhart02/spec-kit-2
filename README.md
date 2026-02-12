# BucketList

A .NET 8 Razor Pages app for managing bucket lists with ideas library support.

## Features
- Register, login, and logout
- Create, edit, and delete bucket lists
- Add, edit, delete, and complete list items
- Browse ideas and add them to your lists

## Prerequisites
- .NET 8 SDK

## Setup
```bash
# Restore dependencies
dotnet restore

# Install EF Core CLI tool (if not already installed)
dotnet tool install --global dotnet-ef

# Create the database (SQLite by default)
dotnet ef database update --project src/BucketList.Web

# Run the app
dotnet run --project src/BucketList.Web
```

## Deploy (Render)
Create a Render **Web Service** using the Docker runtime (it will detect the `Dockerfile`).

Recommended settings:
- **Environment**: Docker
- **Build Command**: (leave blank)
- **Start Command**: (leave blank)

Environment variables:
- `ASPNETCORE_URLS` = `http://0.0.0.0:$PORT`
- `ASPNETCORE_ENVIRONMENT` = `Production`
- `ConnectionStrings__DefaultConnection` = `Data Source=/var/data/bucketlist.db`

Persistent disk (for SQLite):
- **Mount Path**: `/var/data`

## Notes
- Update connection strings in `src/BucketList.Web/appsettings.json` if needed.
- Ideas are seeded automatically on first run.
- If `dotnet-ef` isn't found, add `~/.dotnet/tools` to your PATH.
