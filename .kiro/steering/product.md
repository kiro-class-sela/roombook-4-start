# Product: RoomBook

RoomBook is a small HTTP API for booking meeting rooms in a single office building.

## Core capabilities

- List all rooms, or query rooms that are free for a given time range and minimum capacity.
- Book a room for a named person with a start time, end time, and title.
- Cancel a booking (only by the person who made it, and only before it starts).

## Booking rules

- Rooms are bookable between 08:00 and 18:00.
- Start and end times must land on 30-minute slots (e.g. 09:00, 09:30).
- A booking must start and end on the same day.
- Maximum booking duration is 4 hours.
- Two bookings for the same room cannot overlap.
- Only the original booker can cancel, and only before the booking starts.
