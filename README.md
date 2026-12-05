# MVC-S3 — Session 3 Demo

This repository extends the Session 2 MVC demo with the Session 3 topics:

- Gym domain models and relationships.
- `GymDbContext` with EF Core Fluent API configuration.
- SQL Server dependency injection in `Program.cs`.
- Repository Pattern with `IPlanRepository` and `PlanRepository`.
- Dependency Injection registration and constructor injection.
- Plan Edit GET with `NotFound`, `ViewData`, and `ViewBag`.
- Plan Edit POST with a ViewModel, validation, anti-forgery protection, and PRG.
- `TempData` success message after redirect.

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

Members, memberships, authentication, dashboard analytics, and training-session screens are intentionally not implemented because they belong to later work, not Session 3.
