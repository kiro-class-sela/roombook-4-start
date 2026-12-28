---
inclusion: always
---

# Testing conventions

- Tests use xUnit and live in `tests/RoomBook.Tests`.
- A test name is a sentence with underscores: `Rejects_a_booking_that_overlaps_another`.
- One behavior per test.
- Tests never touch the file system. They use the in-memory fake repositories in `BookingServiceTests`.
- Tests never use the real clock. They pass a fixed time to `BookingService`.
