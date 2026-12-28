---
name: usage-report
description: Produce a room usage report for a date range from the RoomBook data files. Use when someone asks how much the meeting rooms are used, which rooms are busiest, or for a usage or occupancy report.
---

# Room usage report

## Steps

1. Ask for the date range if it was not given. Use whole days.
2. Read `src/RoomBook.Api/data/rooms.json` and `src/RoomBook.Api/data/bookings.json`.
3. Keep the bookings that start inside the date range.
4. For each room, calculate the number of bookings and the total booked hours.
5. Calculate the occupancy of each room: booked hours divided by the bookable hours. A room is bookable 10 hours a day, 08:00 to 18:00.
6. Write the report to `reports/usage-<from>-to-<to>.md`, in the format below.
7. In the chat, give only the three busiest rooms and the path of the report.

## Report format

```
# Room usage, <from> to <to>

| Room | Capacity | Bookings | Booked hours | Occupancy |
|---|---|---|---|---|
| Cedar | 8 | 12 | 18.5 | 37% |

Rooms with no bookings: <names, or "none">
```

## Rules

- Sort the table by booked hours, highest first.
- Round hours to one decimal place and occupancy to a whole percent.
- Do not change the data files.
