using RoomBook.Core.Models;

namespace RoomBook.Core.Storage;

public interface IAuditLog
{
    void Record(string person, string action, string details);
    IReadOnlyList<AuditEntry> Recent(int count);
}

public class JsonAuditLog : IAuditLog
{
    private readonly JsonListFile<AuditEntry> _file;
    private readonly Func<DateTime> _now;

    public JsonAuditLog(string path, Func<DateTime>? now = null)
    {
        _file = new JsonListFile<AuditEntry>(path);
        _now = now ?? (() => DateTime.Now);
    }

    public void Record(string person, string action, string details) =>
        _file.Update(items => items.Add(new AuditEntry(_now(), person, action, details)));

    public IReadOnlyList<AuditEntry> Recent(int count) =>
        _file.Read().OrderByDescending(e => e.At).Take(count).ToList();
}
