# HotelBooking — Evolution Study

This repository preserves three study stages of a Hotel Booking API: a simple monolithic baseline, an intermediate refactor, and a final Clean Architecture implementation. Use branches to inspect each stage.

## Branch mapping
- `main` — final, showcase version (Clean Architecture recommended)
- `base` — initial monolithic version
- `refactor` — incremental refactor of the monolith
- `clean-architecture` — layered Clean Architecture implementation

## What this repo is
This is a study/portfolio project that documents an evolution:
1. Start: simple monolithic API (controllers + services)
2. Improve: incremental refactor and quality improvements
3. Re-architect: split into Domain / Application / Infrastructure (Clean Architecture)

Each branch contains a self-contained working snapshot of that stage.

## Requirements
- .NET SDK (recommended: version 10 depending on the branch)
- Docker (for running a local SQL Server container)
- Visual Studio 2022 / VS Code with C# extension (recommended)

## Environment variables (.env)
Create a `.env` file at the repository root based on the env.template

## Start a local SQL Server with Docker
Run a SQL Server container bound to port `1433` using the values from `.env`:

Start with:

```bash
docker compose up -d
```

## Run EF Core migrations
Once the DB container is up and healthy, create/apply migrations. Replace `AppDbContext` and project names if your solution differs.

Clean Architecture (if `DbContext` lives in `HotelBooking.Infrastructure`):
```bash
cd HotelBookingCleanArquitecture
# create migration (run from repo root)
dotnet ef migrations add InitialCreate --project HotelBooking.Infrastructure --startup-project HotelBooking.Api --context AppDbContext
# apply migration
dotnet ef database update --project HotelBooking.Infrastructure --startup-project HotelBooking.Api --context AppDbContext
```

Monolithic / Refactor (if `DbContext` is inside the API project):
```bash
cd HotelBooking/HotelBooking.Api
# create migration
dotnet ef migrations add InitialCreate --context AppDbContext
# apply migration
dotnet ef database update --context AppDbContext
```

Notes:
- Install EF CLI if missing: `dotnet tool install --global dotnet-ef`.
- Ensure `Microsoft.EntityFrameworkCore.Tools` is referenced in the target project.

## Run the API
After migrations are applied, run the API:

Clean Architecture:
```bash
cd HotelBookingCleanArquitecture/HotelBooking.Api
dotnet run
```

Monolithic / Refactor:
```bash
cd HotelBooking/HotelBooking.Api
dotnet run
```

Open the browser at the printed URL (usually http://localhost:5000).


