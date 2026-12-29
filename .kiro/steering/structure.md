# Project Structure

```
roombook-v2/
├── RoomBook.sln
├── src/
│   ├── RoomBook.Core/          # Domain logic – no HTTP, no ASP.NET dependency
│   │   ├── Models/             # Plain record/class types (Booking, Room, Employee, …)
│   │   ├── Rules/              # Static rule validators (BookingRules, RecurrenceRules)
│   │   ├── Services/           # Domain services (BookingService, RecurringBookingService,
│   │   │                       #   EquipmentService, EmployeeDirectory, UsageReportService)
│   │   └── Storage/            # Repository interfaces (I*Repository, IAuditLog) +
│   │                           #   JSON implementations (Json*Repository, JsonListFile)
│   └── RoomBook.Api/           # ASP.NET Core host
│       ├── Program.cs          # DI wiring and app startup
│       ├── appsettings.json    # Runtime config (DataFolder, MaxAuditEntries)
│       ├── Controllers/        # HTTP controllers (one per domain area)
│       ├── Middleware/         # ErrorHandlingMiddleware, RequestLoggingMiddleware
│       ├── Options/            # RoomBookOptions (typed config binding)
│       └── data/               # JSON data files (rooms.json, bookings.json, …)
└── tests/
    └── RoomBook.Tests/
        ├── *ServiceTests.cs    # One test class per service
        ├── TestDoubles.cs      # Shared in-memory repository fakes (Memory* classes)
        └── GlobalUsings.cs     # Project-wide using directives
```

## Architectural conventions

- **Core has no dependency on the API.** The API project references Core; Core references nothing else.
- **Interfaces in Storage, implementations alongside them.** Each `I*Repository` interface lives next to its `Json*Repository` implementation in `RoomBook.Core/Storage/`.
- **Services take repositories by interface.** This makes them testable without the filesystem; tests inject in-memory fakes from `TestDoubles.cs`.
- **Rules are pure static methods.** `BookingRules.Validate` and `RecurrenceRules` carry no state and return a string error or null.
- **Result objects instead of exceptions.** `BookingResult` and `RecurringResult` carry a `Success` flag and optional payload or error message.
- **All services registered as singletons.** JSON repositories load from disk on first use; in-memory state is held for the lifetime of the process.
