---
name: usage-report
description: Produce a room usage report for a date range from the RoomBook data files, as a markdown file and a diagram. Use when someone asks how much the meeting rooms are used, which rooms are busiest, or for a usage or occupancy report.
---

# Room usage report

## Steps

1. Ask for the date range if it was not given. Use whole days, both ends included.
2. Read `src/RoomBook.Api/data/rooms.json` and `src/RoomBook.Api/data/bookings.json`.
3. Keep the bookings that start inside the date range.
4. For each room, calculate:
   - the number of bookings
   - the booked hours
   - the available hours: 10 hours a day, 08:00 to 18:00, on the working days in the range
   - the occupancy: booked hours divided by available hours
5. Write the report to `reports/usage-<from>-to-<to>.md`, in the format below.
6. Create an artifact with a bar chart of the occupancy of every room. Use the same numbers as the table.
7. In the chat, give the summary line and the path of the report.

## Working days

The office works Sunday to Thursday. Friday and Saturday are not working days. The same rule is in `src/RoomBook.Core/Rules/RecurrenceRules.cs`.

## Report format

```
# Room usage, <from> to <to>

| Room | Floor | Capacity | Bookings | Booked hours | Available hours | Occupancy |
|---|---|---|---|---|---|---|
| Carob | 3 | 16 | 1 | 2.0 | 50.0 | 4.0 % |

Summary: <bookings> bookings, <booked hours> booked hours, <occupancy> % occupancy across <rooms> rooms.
```

## Rules

- Every room appears in the table, also a room with no bookings.
- Sort the table by occupancy, highest first.
- Round hours and occupancy to one decimal place.
- The summary occupancy is the total booked hours divided by the total available hours.
- Do not change the data files.
