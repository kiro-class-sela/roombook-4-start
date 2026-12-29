using RoomBook.Core.Models;

namespace RoomBook.Core.Storage;

public interface IRecurringSeriesRepository
{
    IReadOnlyList<RecurringSeries> GetAll();
    void Add(RecurringSeries series);
}

public class JsonRecurringSeriesRepository : IRecurringSeriesRepository
{
    private readonly JsonListFile<RecurringSeries> _file;

    public JsonRecurringSeriesRepository(string path) => _file = new JsonListFile<RecurringSeries>(path);

    public IReadOnlyList<RecurringSeries> GetAll() => _file.Read();

    public void Add(RecurringSeries series) => _file.Update(items => items.Add(series));
}
