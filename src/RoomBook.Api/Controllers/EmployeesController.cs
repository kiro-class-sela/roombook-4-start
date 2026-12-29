using Microsoft.AspNetCore.Mvc;
using RoomBook.Core.Models;
using RoomBook.Core.Services;
using RoomBook.Core.Storage;

namespace RoomBook.Api.Controllers;

[ApiController]
[Route("api")]
public class EmployeesController : ControllerBase
{
    private readonly EmployeeDirectory _directory;
    private readonly IDepartmentRepository _departments;

    public EmployeesController(EmployeeDirectory directory, IDepartmentRepository departments)
    {
        _directory = directory;
        _departments = departments;
    }

    [HttpGet("employees/{id}")]
    public ActionResult<Employee> GetEmployee(string id) =>
        _directory.Find(id) is { } employee ? employee : NotFound();

    [HttpGet("departments")]
    public IReadOnlyList<Department> GetDepartments() => _departments.GetAll();

    [HttpGet("departments/{id}/employees")]
    public IReadOnlyList<Employee> GetEmployeesOf(string id) => _directory.InDepartment(id);
}
