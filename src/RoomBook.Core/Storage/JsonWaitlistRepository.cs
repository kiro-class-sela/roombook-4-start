using System.Text.Json;
using RoomBook.Core.Models;

namespace RoomBook.Core.Storage;

/// <summary>Keeps the waitlist in one JSON file. Every change rewrites the file.</summary>
public class JsonWaitlistRepository : IWaitlistRepository
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    private readonly string _path;
    private readonly object _lock = new();

    public JsonWaitlistRepository(string path) => _path = path;

    public IReadOnlyList<WaitlistEntry> GetAll()
    {
        lock (_lock) return Load();
    }

    public void Add(WaitlistEntry entry)
    {
        lock (_lock)
        {
            var entries = Load();
            entries.Add(entry);
            Save(entries);
        }
    }

    public void Remove(Guid id)
    {
        lock (_lock)
        {
            var entries = Load();
            entries.RemoveAll(e => e.Id == id);
            Save(entries);
        }
    }

    private List<WaitlistEntry> Load() =>
        File.Exists(_path)
            ? JsonSerializer.Deserialize<List<WaitlistEntry>>(File.ReadAllText(_path), Options) ?? []
            : [];

    private void Save(List<WaitlistEntry> entries) =>
        File.WriteAllText(_path, JsonSerializer.Serialize(entries, Options));
}
