# Expense Tracker — ASP.NET Core MVC

A personal finance tracker built with ASP.NET Core MVC (.NET 8), Entity Framework Core (Code-First), SQL Server LocalDB, and ASP.NET Core Identity. Each user has a private set of categories and transactions, a dashboard with charts, and full CRUD with filtering.

## Features

- User registration and login (ASP.NET Core Identity)
- Per-user income and expense categories (12 defaults auto-seeded on first login)
- Add / edit / delete / view transactions
- Filtering by date range, category, type, and free-text search
- Dashboard with monthly summary, daily trend line chart, and expense-by-category donut chart
- Server-side and client-side validation
- Bootstrap 5 responsive UI with Bootstrap Icons
- TempData success/error notifications

## Tech Stack

| Layer            | Technology                                    |
|------------------|-----------------------------------------------|
| Framework        | ASP.NET Core MVC, .NET 8 (LTS)                |
| Language         | C# 12                                          |
| ORM              | Entity Framework Core 8 (Code-First)          |
| Database         | SQL Server LocalDB                            |
| Authentication   | ASP.NET Core Identity                         |
| UI               | Bootstrap 5, Bootstrap Icons, Chart.js (CDN)  |

## Prerequisites

You need the following installed (all free on Windows):

1. **.NET 8 SDK** — https://dotnet.microsoft.com/download/dotnet/8.0
2. **SQL Server LocalDB** — comes with Visual Studio 2022, or install standalone from https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb
3. **Visual Studio 2022** (recommended) or **VS Code with C# Dev Kit**
4. **EF Core CLI tools** — install once globally:
   ```cmd
   dotnet tool install --global dotnet-ef
   ```

Verify your install:
```cmd
dotnet --version          REM should print 8.0.x or higher
sqllocaldb info           REM should list MSSQLLocalDB
dotnet ef --version       REM should print 8.0.x
```

## Setup (3 steps)

### 1. Restore packages
```cmd
cd ExpenseTracker
dotnet restore
```

### 2. Create the initial EF Core migration and database
From the **ExpenseTracker.Web** folder:
```cmd
cd ExpenseTracker.Web
dotnet ef migrations add InitialCreate
dotnet ef database update
```

The first command generates the `Migrations/` folder with the schema described by the C# models. The second command applies it to LocalDB, creating the `ExpenseTrackerDb` database with all Identity tables plus `Categories` and `Transactions`.

> **Don't want to use migrations?** You can instead run `database/schema.sql` directly against your SQL Server instance. The schema is identical.

### 3. Run the app
```cmd
dotnet run
```
Or open `ExpenseTracker.sln` in Visual Studio 2022 and press **F5**.

The app will start on `https://localhost:7050` (and `http://localhost:5050`). Open the URL, click **Register**, create an account, and you're in. Default categories are seeded automatically on first login.

## Loading sample data (optional)

After registering at least one user, you can populate sample transactions:

```cmd
sqlcmd -S "(localdb)\MSSQLLocalDB" -d ExpenseTrackerDb -i database\sample-data.sql
```

Or open `database/sample-data.sql` in SQL Server Management Studio / Azure Data Studio and execute it. The script picks the first registered user and inserts 20 transactions across the current month.

## Project Structure

```
ExpenseTracker/
├── ExpenseTracker.sln
├── README.md
├── database/
│   ├── schema.sql              # Reference DDL (equivalent to migration output)
│   └── sample-data.sql         # Optional demo transactions
└── ExpenseTracker.Web/
    ├── Controllers/
    │   ├── HomeController.cs           # Dashboard + charts data
    │   ├── TransactionsController.cs   # CRUD + filtering
    │   └── CategoriesController.cs     # CRUD for categories
    ├── Data/
    │   ├── ApplicationDbContext.cs     # EF Core context (extends IdentityDbContext)
    │   └── CategorySeeder.cs           # Default-category seeder
    ├── Models/
    │   ├── ApplicationUser.cs          # Custom user (adds FullName)
    │   ├── Category.cs
    │   ├── Transaction.cs
    │   ├── TransactionType.cs          # enum: Expense=1, Income=2
    │   ├── ErrorViewModel.cs
    │   └── ViewModels/
    │       ├── DashboardViewModel.cs
    │       └── TransactionFilterViewModel.cs
    ├── Views/
    │   ├── Shared/_Layout.cshtml       # Bootstrap 5 layout + navbar
    │   ├── Home/Index.cshtml           # Dashboard
    │   ├── Transactions/               # Index, Create, Edit, Delete, Details
    │   └── Categories/                 # Index, Create, Edit, Delete
    ├── wwwroot/                        # Static files (css/js)
    ├── Properties/launchSettings.json
    ├── appsettings.json                # Contains LocalDB connection string
    └── Program.cs                      # App startup, DI, middleware
```

## How the Code-First flow works

1. **Models** (`Category`, `Transaction`, `ApplicationUser`) describe the schema in C# with data annotations.
2. **DbContext** (`ApplicationDbContext`) inherits from `IdentityDbContext<ApplicationUser>` and exposes `DbSet<>` properties. `OnModelCreating` adds indexes and configures relationships.
3. `dotnet ef migrations add InitialCreate` compares your models to the current database snapshot (none, on first run) and generates a migration file with `Up()` and `Down()` methods.
4. `dotnet ef database update` runs the migration's `Up()` against the connection string in `appsettings.json`.
5. On every app startup, `db.Database.Migrate()` in `Program.cs` applies any pending migrations automatically — so deployments need no manual DB step.

When you change a model later:
```cmd
dotnet ef migrations add AddedNewField
dotnet ef database update
```

## Talking points for interviews

- **Why Code-First?** Schema is version-controlled with the C# code; new team members run one command and have an identical DB. No SQL drift between developers.
- **Why IdentityDbContext?** Re-uses Microsoft's battle-tested authentication tables (`AspNetUsers`, etc.) and lets us extend the user with `FullName` cleanly.
- **Why per-user categories?** Demonstrates a parent-child relationship and a composite unique index (`UserId + Name`). Also means deleting a user cascades cleanly.
- **Why `DeleteBehavior.Restrict` on Transaction → Category?** Prevents accidental data loss; users get a clear error message instead of silent deletes.
- **Where does authorization happen?** Controllers are decorated with `[Authorize]`, and every query is scoped with `.Where(x => x.UserId == userId)` — so even a guessed ID in the URL returns NotFound.

## Common issues

| Problem | Fix |
|---|---|
| `dotnet ef` not recognized | Run `dotnet tool install --global dotnet-ef` and re-open the terminal |
| `Cannot open database "ExpenseTrackerDb"` | Run `dotnet ef database update` |
| LocalDB instance won't start | Run `sqllocaldb start MSSQLLocalDB` |
| HTTPS cert warning on first run | Run `dotnet dev-certs https --trust` |
| Want to reset everything | `dotnet ef database drop -f` then `dotnet ef database update` |

## License

MIT — use freely for your portfolio.
