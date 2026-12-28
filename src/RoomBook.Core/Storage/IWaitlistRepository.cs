using RoomBook.Core.Models;

namespace RoomBook.Core.Storage;

public interface IWaitlistRepository
{
    IReadOnlyList<WaitlistEntry> GetAll();
    void Add(WaitlistEntry entry);
    void Remove(Guid id);
}
