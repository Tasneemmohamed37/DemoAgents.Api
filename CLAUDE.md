# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build and Run

```bash
dotnet build
dotnet run                          # starts on http://localhost:5000
dotnet run --launch-profile https   # starts on https://localhost:5001
```

The project targets **.NET 10** (preview). Ensure the .NET 10 SDK is installed.

## Architecture

This is a single-project ASP.NET Core Web API with no solution file. It implements a CRUD REST API for products.

**Key design decisions:**
- **In-memory database** via EF Core `UseInMemoryDatabase("DemoAgentsDb")` -- data does not persist across restarts
- **No service/repository layer** -- the controller talks directly to `AppDbContext`
- **Record-based DTOs** in `DTOs/ProductDtos.cs` with manual mapping via a static `ToResponse` helper in the controller
- **OpenAPI** is mapped only in Development environment (`app.MapOpenApi()`)
- Primary constructor DI is used throughout (controller and DbContext)

**API base path:** `api/products`

## Project Layout

- `Program.cs` -- app bootstrap, DI registration, middleware pipeline
- `Controllers/` -- API controllers (currently `ProductsController`)
- `Models/` -- EF Core entity classes
- `DTOs/` -- request/response record types
- `Data/` -- `AppDbContext` with Fluent API configuration
