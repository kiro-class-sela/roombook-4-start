# RoomBook

RoomBook is a small service for booking meeting rooms in one office building.

It is the sample project of the Kiro workshop. You do not need to run it. You work on it with Kiro.

## What it does

- Lists the meeting rooms, and finds the rooms that are free at a given time.
- Books a room for a person, for a time range.
- Cancels a booking.

## The booking rules

- Rooms can be booked between 08:00 and 18:00.
- A booking starts and ends on a 30-minute slot, on the same day.
- A booking is at most 4 hours long.
- Two bookings of the same room cannot overlap.
- Only the person who made a booking can cancel it, and only before it starts.

## The layout

| Folder | What is in it |
|---|---|
| `src/RoomBook.Core` | The models, the booking rules, the booking service and the storage |
| `src/RoomBook.Api` | The HTTP API and the data files |
| `tests/RoomBook.Tests` | The tests of the booking service |
| `.kiro` | The Kiro environment of this project |

## The API

| Request | What it does |
|---|---|
| `GET /api/rooms` | All rooms |
| `GET /api/rooms/{id}` | One room |
| `GET /api/rooms/free?start=&end=&capacity=` | Rooms that are free in the time range |
| `GET /api/bookings?roomId=` | The bookings of one room |
| `POST /api/bookings` | Book a room |
| `DELETE /api/bookings/{id}?requestedBy=` | Cancel a booking |

## More than bookings

| Area | Where | What it does |
|---|---|---|
| Weekly series | `RecurringBookingService`, `RecurrenceRules` | Books the same room every week. Every meeting follows the booking rules. |
| Equipment | `EquipmentService` | Which room has a projector, a screen or a camera. |
| Employees | `EmployeeDirectory` | Employees and departments, from the HR export. Read only. |
| Reports | `UsageReportService` | Booked hours and occupancy of every room. |
| Audit | `IAuditLog` | Who changed equipment or created a series. |

More endpoints: `/api/series`, `/api/equipment`, `/api/rooms/{id}/equipment`, `/api/employees/{id}`, `/api/departments`, `/api/reports/usage`, `/api/reports/audit`, `/api/health`.

## For developers

The project targets .NET 9.

```
dotnet build
dotnet test
dotnet run --project src/RoomBook.Api
```
