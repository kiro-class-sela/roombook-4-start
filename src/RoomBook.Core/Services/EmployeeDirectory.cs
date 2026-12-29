using RoomBook.Core.Models;
using RoomBook.Core.Storage;

namespace RoomBook.Core.Services;

public class EmployeeDirectory
{
    private readonly IEmployeeRepository _employees;
    private readonly IDepartmentRepository _departments;

    public EmployeeDirectory(IEmployeeRepository employees, IDepartmentRepository departments)
    {
        _employees = employees;
        _departments = departments;
    }

    public Employee? Find(string id) => _employees.Find(id);

    public IReadOnlyList<Employee> InDepartment(string departmentId) =>
        _employees.GetAll().Where(e => e.DepartmentId == departmentId).OrderBy(e => e.FullName).ToList();

    public Department? DepartmentOf(string employeeId) =>
        _employees.Find(employeeId) is { } employee ? _departments.Find(employee.DepartmentId) : null;
}
