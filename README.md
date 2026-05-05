# Contest Manager

This solution is an ASP.NET Core MVC 9 sample project for managing a programming contest. It uses Entity Framework Core with SQLite, Bootstrap for layout, sessions, cookies, TempData, and a live schedule page that highlights the current competition block based on the clock.

## What you need installed

- .NET 9 SDK
- Optional: the global `dotnet-ef` tool if you want to create new migrations from the command line

## How to run the site

1. Open a terminal in the `ContestManager` project folder.
2. Run `dotnet run`.
3. Open the URL shown in the console, for example `http://localhost:5074`.

The first launch creates `contest.db` in the project folder, applies migrations, seeds three demo contestants, and inserts same day competition slots when none exist yet for the current calendar date.

## Running on another computer

Copy the whole project folder, including the `Migrations` folder. Install the same .NET SDK version, then run `dotnet restore` and `dotnet run` in the project directory.

You do **not** have to run `dotnet ef database update` first. On startup, `DbInitializer` calls `MigrateAsync`, which applies any pending migrations and creates `contest.db` if it is missing. Running `dotnet ef database update` manually is optional and does the same migration step without starting the web app.

If you copy an existing `contest.db` file from your first machine, that database travels with your data. If you omit it, a fresh database is created from migrations and seed data the first time the app runs.

## Project structure in plain language

- `Models` holds database entities such as `Contestant` and `CompetitionSlot`. XML comments in these files explain each property for graders and teammates.
- `Data` contains `ContestDbContext` and `DbInitializer`. The context maps tables and indexes. The initializer calls `MigrateAsync` at startup and adds demo schedule rows for today when needed.
- `Controllers` contains MVC actions. `ContestantsController` covers list, create, edit, delete, details, and check in. `ReportsController` builds the summary page. `LiveScheduleController` uses attribute routing for the live board.
- `ViewModels` groups data for list, report, and live board screens so Razor views stay strongly typed.
- `Views` contains Razor pages. Shared chrome lives under `Views/Shared`.
- `Migrations` stores EF Core migration history for the relational schema and static contestant seed rows.

## Routes worth knowing

- Default pattern: `{controller}/{action}/{id?}`.
- Named conventional route `checkin` maps to `GET /contest/checkin/{id}` for quick check in links.
- Attribute route on `LiveScheduleController`: `GET /competition/live-board` with optional `?day=yyyy-MM-dd` to jump to another calendar date.

## Features checklist (class project)

- **EF Core relational database**: SQLite file `contest.db`, `ContestDbContext`, migrations under `Migrations`, static seed data for contestants in `OnModelCreating`, runtime seed for schedule rows in `DbInitializer`.
- **Multi page MVC**: Home, contestant CRUD pages, report page, live board page.
- **Custom route**: `contest/checkin/{id}` in `Program.cs`.
- **Attribute route**: `[Route("competition")]` and `[HttpGet("live-board")]` on `LiveScheduleController`.
- **Strongly typed views and tag helpers**: Create and Edit forms use `asp-for` helpers and validation spans.
- **Collections and conditional Razor**: Contestant list table and report sections branch on empty collections.
- **Bootstrap**: Navbar, cards, tables, alerts, responsive grid.
- **Model binding**: Create and Edit bind `Contestant`. List binds `search`, `division`, and `sort` from the query string. Details binds `id` from the route.
- **Search and filter**: Contestant list filters by text and division, with sorting choices.
- **Validation**: Data annotations on `Contestant` plus `ModelState` checks in POST actions.
- **ViewBag, ViewData, ViewModel, TempData**: List uses `ViewBag` and `ViewData`, details uses `ViewBag` title, report uses `ViewData` timestamp, list and report use view models, success messages use `TempData`.
- **Session**: Stores the last non empty division filter when the filter form is submitted.
- **Cookies**: Remembers sort order and division filter between visits.
- **Report page**: Totals, checked in counts, division grouping, and a list of contestants who still need check in.

## Live competition board behavior

The board reads `CompetitionSlot` rows for the selected day. Each row has a start time, end time, division label, and board label. The controller labels each row as Past, Live, or Upcoming based on `DateTime.Now`. The Razor page adds a client script that refreshes the clock label every second and prints a short status line for the next block.

## Common commands

```bash
dotnet build
dotnet run
dotnet ef migrations add YourMigrationName
dotnet ef database update
```

If you change model classes or fluent configuration, add a new migration before you deploy so `MigrateAsync` does not warn about pending model changes.

## Notes for instructors

Naming is kept readable on purpose. There are a few short comments where something is not obvious (custom check in route, startup migration, etc.).
