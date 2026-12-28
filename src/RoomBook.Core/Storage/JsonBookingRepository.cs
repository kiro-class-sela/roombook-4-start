using System.Text.Json;
using RoomBook.Core.Models;

namespace RoomBook.Core.Storage;

/// <summary>Keeps all bookings in one JSON file. Every change rewrites the file.</summary>
public class JsonBookingRepository : IBookingRepository
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    private readonly string _path;
    private readonly object _lock = new();

    public JsonBookingRepository(string path) => _path = path;

    public IReadOnlyList<Booking> GetAll()
    {
        lock (_lock) return Load();
    }

    public Booking? Find(Guid id) => GetAll().FirstOrDefault(b => b.Id == id);

    public void Add(Booking booking)
    {
        lock (_lock)
        {
            var bookings = Load();
            bookings.Add(booking);
            Save(bookings);
        }
    }

    public void Remove(Guid id)
    {
        lock (_lock)
        {
            var bookings = Load();
            bookings.RemoveAll(b => b.Id == id);
            Save(bookings);
        }
    }

    private List<Booking> Load() =>
        File.Exists(_path)
            ? JsonSerializer.Deserialize<List<Booking>>(File.ReadAllText(_path), Options) ?? []
            : [];

    private void Save(List<Booking> bookings) =>
        File.WriteAllText(_path, JsonSerializer.Serialize(bookings, Options));
}
