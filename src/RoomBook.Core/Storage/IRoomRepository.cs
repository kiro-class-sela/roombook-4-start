using RoomBook.Core.Models;

namespace RoomBook.Core.Storage;

public interface IRoomRepository
{
    IReadOnlyList<Room> GetAll();
    Room? Find(string id);
}
