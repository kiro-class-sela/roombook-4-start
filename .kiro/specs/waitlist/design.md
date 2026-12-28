# Design: waitlist for meeting rooms

## Overview

The waitlist is added to `RoomBook.Core` as a new service next to `BookingService`. Storage follows the existing pattern: a repository interface and a JSON implementation. The API gets one new controller.

## Components

| Component | Where | Responsibility |
|---|---|---|
| `WaitlistEntry` | `Core/Models` | One person waiting for one room and one time range. Holds the time the hold ends, when the room is held for this person. |
| `IWaitlistRepository`, `JsonWaitlistRepository` | `Core/Storage` | Stores the entries in `data/waitlist.json`. |
| `WaitlistService` | `Core/Services` | Join, leave, hold, confirm, pass, expire. |
| `BookingService` | `Core/Services` | Changed: `Cancel` starts a hold. `Book` rejects a held room. |
| `WaitlistController` | `Api/Controllers` | `POST /api/waitlist`, `DELETE /api/waitlist/{id}`, `GET /api/waitlist/offers?person=`, `POST /api/waitlist/{id}/confirm`. |

## Data model

```
WaitlistEntry
  Id          Guid
  RoomId      string
  Person      string
  Start, End  DateTime
  JoinedAt    DateTime     order in the waitlist
  HeldUntil   DateTime?    null when the room is not held for this entry
```

## Behavior

- **Order.** The waitlist of a room and a time range is ordered by `JoinedAt`.
- **Hold.** On cancel, the first entry gets `HeldUntil = min(now + 15 minutes, Start)`.
- **No background job.** Expired holds and expired entries are resolved lazily: every call to `WaitlistService` and to `BookingService.Book` first passes expired holds to the next entry and removes entries whose time range has started. This keeps the project free of timers.
- **Confirm.** Creates the booking through `BookingService`, so every booking rule applies (requirement 10 of the business document).

## Error handling

Every rejection returns a `BookingResult` with an error text, as the existing services do. Controllers return `400 Bad Request` with that text.

## Testing strategy

- Unit tests of `WaitlistService` with in-memory fake repositories and a fixed clock, one test per acceptance criterion.
- The clock is moved forward in tests to check holds that expire.
- No test touches the file system.
