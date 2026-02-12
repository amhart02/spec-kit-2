# Research Decisions

## Decision: ASP.NET Core 8 Web App
- **Rationale**: Native .NET stack, mature auth, Razor Pages or MVC for rapid UI.
- **Alternatives considered**: Blazor WebAssembly, SPA + separate API.

## Decision: EF Core with SQLite (dev) and PostgreSQL (prod-ready)
- **Rationale**: SQLite is simple for local development; PostgreSQL is robust for production.
- **Alternatives considered**: SQL Server, MySQL.

## Decision: ASP.NET Core Identity for authentication
- **Rationale**: Built-in user management, secure password hashing, extensible.
- **Alternatives considered**: Custom auth tables, third-party auth providers.

## Decision: BackgroundService daily sweep for reminders
- **Rationale**: Minimal dependencies; schedules daily checks to send monthly reminders.
- **Alternatives considered**: Quartz.NET, Hangfire.

## Decision: REST API contract for list operations
- **Rationale**: Simple and widely supported; aligns with CRUD operations.
- **Alternatives considered**: GraphQL.
