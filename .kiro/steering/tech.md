# Tech Stack

## Runtime & language

- .NET 9, C# with nullable reference types enabled and implicit usings enabled.

## Frameworks & libraries

- **ASP.NET Core** (minimal hosting, attribute-routing controllers) — HTTP API layer.
- **xUnit** — unit test framework.
- **coverlet** — code coverage collection.

## Persistence

- JSON files (`data/rooms.json`, `data/bookings.json`) read and written at runtime via repository classes. No database.

## Common commands

```bash
# Build the solution
dotnet build

# Run all tests
dotnet test

# Run the API (default port defined in Properties/launchSettings.json)
dotnet run --project src/RoomBook.Api
```
