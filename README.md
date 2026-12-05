# MVC-S2 — Session 2 Demo

This repository contains only the Session 2 MVC demo:

- Gym domain models and relationships.
- `GymDbContext` with EF Core Fluent API configuration.
- SQL Server dependency injection in `Program.cs`.
- `PlansController.Index()` using `IQueryable` and one final `ToListAsync()`.
- Razor `Index.cshtml`, `_Layout.cshtml`, `_ViewStart.cshtml`, and `_ViewImports.cshtml`.

## Requirements

- .NET SDK 9.
- SQL Server LocalDB, or a SQL Server connection in `appsettings.json`.

## Run

```powershell
dotnet restore
dotnet run
```

The app opens on `/Plans`. On first run, the demo creates the database and inserts three sample plans using `EnsureCreatedAsync()`.

## Scope

CRUD controllers, memberships, authentication, dashboard analytics, and training-session screens are intentionally not implemented because they belong to later work, not Session 2.
