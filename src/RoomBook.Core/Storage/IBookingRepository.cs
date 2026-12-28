using RoomBook.Core.Models;

namespace RoomBook.Core.Storage;

public interface IBookingRepository
{
    IReadOnlyList<Booking> GetAll();
    Booking? Find(Guid id);
    void Add(Booking booking);
    void Remove(Guid id);
}
