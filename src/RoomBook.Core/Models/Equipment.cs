namespace RoomBook.Core.Models;

public record Equipment(string Id, string Name);

/// <summary>How many units of one kind of equipment a room has.</summary>
public record RoomEquipment(string RoomId, string EquipmentId, int Quantity);
