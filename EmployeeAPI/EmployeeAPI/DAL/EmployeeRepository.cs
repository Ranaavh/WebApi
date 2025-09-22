using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Dapper; //tried new
using EmployeeAPI.Models;
using EmployeeAPI.Repositories;


public class EmployeeRepository : IEmployeeRepository
{
    private readonly string _connectionString;

    public EmployeeRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IEnumerable<Employee> GetAllEmployees()
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            return connection.Query<Employee>("SELECT * FROM EmployeesApi");
        }
    }

    public Employee GetEmployeeById(int employeeId)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            return connection.QuerySingleOrDefault<Employee>("SELECT * FROM EmployeesApi WHERE EmployeeID = @EmployeeID",new { EmployeeID = employeeId });
        }
    }

    public void AddEmployee(Employee employee)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            var query = "INSERT INTO EmployeesApi (Name, Department, Position, Email) VALUES (@Name, @Department, @Position, @Email)";
            connection.Execute(query,employee);
        }
    }
}
