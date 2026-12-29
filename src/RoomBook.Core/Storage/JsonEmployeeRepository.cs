using RoomBook.Core.Models;

namespace RoomBook.Core.Storage;

/// <summary>Employees come from the HR export. RoomBook only reads them.</summary>
public class JsonEmployeeRepository : IEmployeeRepository
{
    private readonly JsonListFile<Employee> _file;

    public JsonEmployeeRepository(string path) => _file = new JsonListFile<Employee>(path);

    public IReadOnlyList<Employee> GetAll() => _file.Read();

    public Employee? Find(string id) =>
        _file.Read().FirstOrDefault(e => string.Equals(e.Id, id, StringComparison.OrdinalIgnoreCase));
}

public class JsonDepartmentRepository : IDepartmentRepository
{
    private readonly JsonListFile<Department> _file;

    public JsonDepartmentRepository(string path) => _file = new JsonListFile<Department>(path);

    public IReadOnlyList<Department> GetAll() => _file.Read();

    public Department? Find(string id) => _file.Read().FirstOrDefault(d => d.Id == id);
}
