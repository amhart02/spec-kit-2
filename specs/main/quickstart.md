# Quickstart

## Prerequisites
- .NET 8 SDK
- Optional: PostgreSQL (if using the production-ready provider)

## Run (once code is scaffolded)
```bash
# Restore dependencies
dotnet restore

# Apply EF Core migrations (SQLite by default)
dotnet ef database update --project src/BucketList.Web

# Run the web app
dotnet run --project src/BucketList.Web
```

## Notes
- Configure the database provider in `appsettings.json`.
