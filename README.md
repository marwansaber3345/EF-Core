# EF-Core

A learning repository for **Entity Framework Core**. It follows the code-first workflow on SQL Server and shows each core topic in a small, runnable example: modeling, relationships, migrations, Fluent API, and CRUD with different loading strategies.

> Status: learning project. It is not a production app. For EF Core applied to a real domain, see the HHMS hospital system (n8n and backend work) linked from my GitHub profile.

## Tech

- .NET 10 (`net10.0`), C#
- Entity Framework Core 10.0.0 (`SqlServer`, `Design`, `Tools`, `Proxies`)
- SQL Server (local instance)
- Docker support files (`Dockerfile`, `.dockerignore`)

## Project structure

| Path | What it is |
| --- | --- |
| `AppdbContext.cs` | The `DbContext`: DbSets, Fluent API configuration |
| `Connections.cs` | Connection string holder (to be moved to `appsettings.json`, see Roadmap) |
| `Models/` | Entity classes |
| `Migrations/` | 6 migrations plus the model snapshot |
| `Program.cs` | Entry point of the model project |
| `CRUD/` | Console project that demonstrates CRUD and loading strategies |

## Entities and relationships

Entities: `Student`, `Department`, `Grade`, `Book`, `StudentBook`, `clsAttendances`, `ClsInvoice`.

| Relationship | Type | How it is configured |
| --- | --- | --- |
| Student - Grade | One-to-one | Fluent API: `HasOne` / `WithOne` / `HasForeignKey<Grade>` |
| Student - Department | One-to-many | Foreign key `DepartmentID` on `Student` |
| Student - clsAttendances | One-to-many | `[ForeignKey]` annotation on `StudentId` |
| Student - Book | Many-to-many | Join entity `StudentBook` with composite key `(StudentId, BookId)` via `HasKey` |

`ClsInvoice` is a standalone entity used to demonstrate default values and a computed column.

## What each topic demonstrates

- **Code-first and migrations**: the schema is generated from the classes. The history includes a delete-behavior change and a drop-and-recreate of the join table.
- **Data annotations**: `[Required]`, `[MaxLength]`, `[Key]`, `[ForeignKey]`.
- **Fluent API**: composite keys, one-to-one configuration, `HasDefaultValue` (`qty`, `UnitPrice`), `HasDefaultValueSql("GETDATE()")` (`InvoiceDate`), `HasComputedColumnSql("[qty] * [UnitPrice]")` (`TotalAmount`).
- **Delete behavior**: a loop over all foreign keys sets `DeleteBehavior.Restrict`, so deleting a parent that still has children fails by design.
- **CRUD** (`CRUD/Program.cs`): Create, Read, Update, Delete (the delete step uses `AsNoTracking` and intentionally hits the Restrict rule).
- **Loading related data**: eager loading (`Include` with `Where`) and explicit loading (`Entry().Reference().Load()` and `Entry().Collection().Load()`).

## How to run

Requirements: .NET 10 SDK, SQL Server (local), and the `dotnet-ef` tool.

```bash
git clone https://github.com/marwansaber3345/EF-Core.git
cd EF-Core

# once
dotnet tool install --global dotnet-ef

# create the database from the migrations
dotnet ef database update

# run the CRUD demo
dotnet run --project CRUD
```

### Connection string

The default connection string is in `Connections.cs`:

```
Server=.;Database=EFCore02DB;Integrated Security=True;TrustServerCertificate=True;
```

Change `Server` if your SQL Server instance has a different name (for example `.\SQLEXPRESS`), then run `dotnet ef database update` again.

Note: the Delete step in the CRUD demo throws on purpose to show `DeleteBehavior.Restrict`. Comment it out in `CRUD/Program.cs` to see the loading examples run after it.

## Roadmap

- [ ] Move the connection string to `appsettings.json` and register the context with `AddDbContext`
- [ ] Async APIs (`SaveChangesAsync`, `ToListAsync`)
- [ ] LINQ queries: projection with `Select`, `GroupBy`, joins, pagination
- [ ] Transactions and a `rowVersion` concurrency token
- [ ] Seed data with `HasData`
- [ ] Repository and Unit of Work patterns
- [ ] Unit tests with the EF Core InMemory or SQLite provider
- [ ] Apply the same ideas to the HHMS domain (Patient, Doctor, Appointment)
