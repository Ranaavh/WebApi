namespace EmployeeAPI.Repositories;
using System.Collections.Generic;
using EmployeeAPI.Models;

public interface IEmployeeRepository
{
    IEnumerable<Employee> GetAllEmployees();
    Employee GetEmployeeById(int employeeId);
    void AddEmployee(Employee employee);

}
