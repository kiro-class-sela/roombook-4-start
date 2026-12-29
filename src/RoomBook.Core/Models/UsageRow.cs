namespace RoomBook.Core.Models;

public record UsageRow(string RoomId, string RoomName, int Capacity, int Bookings, double BookedHours, double Occupancy);
