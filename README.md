# MVC-S4 — Session 4 Demo

This repository extends the Session 3 MVC demo with the Session 4 topics:

- Gym domain models and relationships.
- `GymDbContext` with EF Core Fluent API configuration.
- SQL Server dependency injection in `Program.cs`.
- Repository Pattern with `IPlanRepository` and `PlanRepository`.
- Dependency Injection registration and constructor injection.
- Plan Edit GET with `NotFound`, `ViewData`, and `ViewBag`.
- Plan Edit POST with a ViewModel, validation, anti-forgery protection, and PRG.
- `TempData` success message after redirect.
- Service Layer with business rules separated from controllers and repositories.
- Plan Activate/Deactivate through a protected POST action.
- Client-side validation with jQuery Validation and Unobtrusive Validation.
- Member CRUD with ViewModels, validation, and AutoMapper.
- Trainer CRUD as the Session 4 task, including specialty enum, uniqueness rules, and delete protection for future sessions.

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

Memberships, authentication, dashboard analytics, and training-session management are intentionally not implemented because they belong to later work, not Session 4.
