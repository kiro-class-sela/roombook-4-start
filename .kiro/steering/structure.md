# Project Structure

```
RoomBook.sln
src/
  RoomBook.Core/           # Domain logic — no ASP.NET dependency
    Models/
      Room.cs              # record Room(Id, Name, Capacity, Floor)
      Booking.cs           # record Booking(Id, RoomId, BookedBy, Start, End, Title)
    Rules/
      BookingRules.cs      # Static validation logic (times, slots, duration)
    Services/
      BookingService.cs    # Orchestrates booking, cancellation, and free-room queries
      BookingResult.cs     # Result type returned by BookingService methods
    Storage/
      IRoomRepository.cs   # Interface: GetAll, Find
      IBookingRepository.cs# Interface: GetAll, Find, Add, Remove
      JsonRoomRepository.cs
      JsonBookingRepository.cs

  RoomBook.Api/            # ASP.NET Core web host
    Controllers/
      RoomsController.cs   # GET /api/rooms, GET /api/rooms/free
      BookingsController.cs# GET/POST /api/bookings, DELETE /api/bookings/{id}
    data/
      rooms.json           # Seed data for rooms (copied to output)
      bookings.json        # Persisted bookings (copied to output)
    Program.cs             # Minimal host setup, DI wiring
    appsettings.json

tests/
  RoomBook.Tests/
    BookingServiceTests.cs # xUnit tests for BookingService using in-memory fakes
    GlobalUsings.cs

.kiro/
  steering/                # AI assistant context files
```

## Architectural conventions

- `RoomBook.Core` has no reference to ASP.NET Core. All business logic lives here.
- Repositories are injected as interfaces; concrete JSON implementations are registered as singletons in `Program.cs`.
- `BookingService` accepts an optional `Func<DateTime> now` parameter to allow time-controlled testing.
- Tests use private `FakeRooms` and `FakeBookings` inner classes — no mocking framework.
- Controllers are thin: they call `BookingService`, then map `BookingResult.Success` to `Ok`/`NoContent` or `BadRequest(error)`.
