using System.Text.Json;
using RoomBook.Core.Models;

namespace RoomBook.Core.Storage;

/// <summary>Reads the list of rooms from a JSON file. Rooms are not changed through the application.</summary>
public class JsonRoomRepository : IRoomRepository
{
    private readonly List<Room> _rooms;

    public JsonRoomRepository(string path) =>
        _rooms = JsonSerializer.Deserialize<List<Room>>(File.ReadAllText(path),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];

    public IReadOnlyList<Room> GetAll() => _rooms;

    public Room? Find(string id) => _rooms.FirstOrDefault(r => r.Id == id);
}
