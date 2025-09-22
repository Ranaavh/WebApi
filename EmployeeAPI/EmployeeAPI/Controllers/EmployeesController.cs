using Microsoft.AspNetCore.Mvc;
using EmployeeAPI.Models;
using EmployeeAPI.Repositories;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeRepository _employeerepository;

    public EmployeesController(IEmployeeRepository repository)
    {
        _employeerepository = repository;
    }

    [HttpGet]
    public IActionResult GetEmployees()
    {
        var employees = _employeerepository.GetAllEmployees();
        return Ok(employees);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetEmployeeById(int id)
    {
        var employee = _employeerepository.GetEmployeeById(id);
        if (employee == null)
            return NotFound($"Employee with ID {id} not found.");
        return Ok(employee);
    }

    [HttpPost]
    public IActionResult AddEmployee([FromBody] Employee employee)
    {
        if (employee == null) return BadRequest("Invalid data.");
        _employeerepository.AddEmployee(employee);
        return Ok("Employee added successfully.");
    }

  
}
