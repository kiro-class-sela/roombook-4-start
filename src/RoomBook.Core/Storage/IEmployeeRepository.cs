using RoomBook.Core.Models;

namespace RoomBook.Core.Storage;

public interface IEmployeeRepository
{
    IReadOnlyList<Employee> GetAll();
    Employee? Find(string id);
}

public interface IDepartmentRepository
{
    IReadOnlyList<Department> GetAll();
    Department? Find(string id);
}
