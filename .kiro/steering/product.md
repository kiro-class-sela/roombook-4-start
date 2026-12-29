# Product

RoomBook is a small HTTP service for booking meeting rooms in a single office building.

## Core capabilities

- List all rooms; find rooms free in a given time range (with optional minimum capacity).
- Book a room for a named person with a title, start time, and end time.
- Cancel a booking (owner only, before it starts).
- Weekly recurring series: book the same room every week under one series.
- Equipment catalog: track which rooms have projectors, screens, cameras, etc.
- Employee and department directory (read-only, from HR export).
- Usage reports: booked hours and occupancy per room.
- Audit log: records equipment changes and series creation.

## Booking rules (enforced in `BookingRules.cs`)

- Hours: 08:00–18:00 only.
- Slots: start and end must be on 30-minute boundaries.
- Max duration: 4 hours.
- Same-day: start and end on the same calendar day.
- No overlap: a room cannot have two bookings at the same time.
- Cancellation: only the original booker can cancel, and only before the booking starts.
