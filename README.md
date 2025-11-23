# TrueCast

A layered ASP.NET Core solution (Application, Core, Infrastructure) with an MVC/web frontend.

## Overview
This document explains how to run the application for the first time, configure the database connection, and apply Entity Framework Core migrations (both when migrations already exist and when starting fresh).

## Quick links
- Solution: OVS.sln
- Projects:
  - Application/ — application services, DTOs, use-cases
  - Core/ — domain entities and interfaces
  - Infrastructure/ — data access, EF Core repositories, and migrations
  - OVS.web/ — ASP.NET Core web frontend (startup project)

## Prerequisites
- .NET SDK (run `dotnet --version` to check)
- A supported database (SQL Server, PostgreSQL, SQLite, etc.)
- dotnet-ef tool:
  - Install globally (PowerShell):
    ```
    dotnet tool install --global dotnet-ef
    ```
  - Or restore local tools (if a tool manifest is present):
    ```
    dotnet tool restore
    ```

## Quick Start (first run)
1. Clone repository and open the solution:
   - git clone <repo-url>
   - cd <repo-root>

2. Configure the database connection
   - Edit `OVS.web/appsettings.json` or `OVS.web/appsettings.Development.json` and set `ConnectionStrings:DefaultConnection`.
   - Example (SQL Server):
     ```
     "ConnectionStrings": {
       "DefaultConnection": "Server=.;Database=TrueCastDb;User Id=sa;Password=Your_password123;Trusted_Connection=False;MultipleActiveResultSets=true"
     }
     ```
   - Or set environment variable (PowerShell):
     ```
     $env:ConnectionStrings__DefaultConnection = "Server=...;Database=...;User Id=...;Password=..."
     ```

3. Restore and build
   ```
   dotnet restore
   dotnet build
   ```

4. Migrations (EF Core)
   - Ensure `dotnet ef` works:
     ```
     dotnet ef --version
     ```
   - If migrations already exist (apply them):
     ```
     dotnet ef database update --project Infrastructure --startup-project OVS.web
     ```
     This applies pending migrations from the Infrastructure project using OVS.web as the startup project.

   - If no migrations exist (create + apply):
     ```
     dotnet ef migrations add InitialCreate --project Infrastructure --startup-project OVS.web
     dotnet ef database update --project Infrastructure --startup-project OVS.web
     ```
     Replace `InitialCreate` with a descriptive migration name if desired.

   - If your DbContext is in a different assembly or uses a different migration folder, adjust the `--project` and `--startup-project` arguments accordingly.

5. Run the web app
   - From repo root:
     ```
     dotnet run --project OVS.web
     ```
   - Or open `OVS.sln` in Visual Studio and set `OVS.web` as the startup project, then run/debug.

## Troubleshooting
- "dotnet ef" not found: install the tool (`dotnet tool install --global dotnet-ef`) or run `dotnet tool restore`.
- Migration errors: confirm the correct `DbContext` registration and that `--project` points to the migrations assembly and `--startup-project` points to the web/startup assembly.
- Connection errors: verify connection string, ensure DB server is reachable, and credentials are correct.
- If you use Docker or CI, prefer environment variables or secret stores for credentials.

## Notes
- Keep migrations in the Infrastructure project by default.
- Use `OVS.web` as the startup project when running or applying migrations.
- Replace sample connection strings and placeholder names with real values for your environment.