# Tech Stack

## Runtime & language

- .NET 9, C# with nullable reference types enabled and implicit usings.

## Projects

| Project | SDK |
|---|---|
| `RoomBook.Core` | `Microsoft.NET.Sdk` (class library) |
| `RoomBook.Api` | `Microsoft.NET.Sdk.Web` (ASP.NET Core minimal hosting, controller-based routing) |
| `RoomBook.Tests` | `Microsoft.NET.Sdk` (test project) |

## Key libraries

- **ASP.NET Core** – HTTP layer, middleware pipeline, `IOptions<T>` configuration.
- **xUnit 2.4** – unit test framework (`[Fact]`, `[Theory]`, `[InlineData]`).
- **coverlet** – code coverage collection.
- No ORM, no external database — all persistence is flat JSON files via custom repository classes.

## Storage

Each repository reads and writes a single JSON file in `src/RoomBook.Api/data/`. The path is resolved at startup from `appsettings.json` (`RoomBook:DataFolder`).

## Common commands

```bash
dotnet build          # build all projects
dotnet test           # run all tests
dotnet run --project src/RoomBook.Api   # start the API (default port in launchSettings)
```

## Configuration

`appsettings.json` → section `RoomBook`:
- `DataFolder` – relative path to the JSON data files (default `data`).
- `MaxAuditEntries` – how many audit entries to return (default `100`).
