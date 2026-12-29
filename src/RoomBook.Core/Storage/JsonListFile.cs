using System.Text.Json;

namespace RoomBook.Core.Storage;

/// <summary>A list of items kept in one JSON file. Every change rewrites the file.</summary>
public class JsonListFile<T>
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    private readonly string _path;
    private readonly object _lock = new();

    public JsonListFile(string path) => _path = path;

    public List<T> Read()
    {
        lock (_lock) return Load();
    }

    public void Update(Action<List<T>> change)
    {
        lock (_lock)
        {
            var items = Load();
            change(items);
            File.WriteAllText(_path, JsonSerializer.Serialize(items, Options));
        }
    }

    private List<T> Load() =>
        File.Exists(_path) ? JsonSerializer.Deserialize<List<T>>(File.ReadAllText(_path), Options) ?? [] : [];
}
