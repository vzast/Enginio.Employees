using Dapper;
using Enginio.Employees.Application.Interfaces;
using Enginio.Employees.Domain.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Enginio.Employees.Presistance.Repository;

internal class EmployeeRepository : IEmployeeRepository
{
    private readonly IDbConnection _connection;

    public EmployeeRepository(IDbConnection connection)
    {
        _connection = connection;
    }

    public async Task<List<Employee>> GetEmployeeTreeAsync(int rootId)
    {
        const string sql = @"
            WITH employee_tree AS (
                -- Anchor member: start from the root employee
                SELECT Id, ManagerId, Name
                FROM Employees
                WHERE Id = @RootId

                UNION ALL

                -- Recursive member: find subordinates
                SELECT e.Id, e.ManagerId, e.Name
                FROM Employees e
                INNER JOIN employee_tree et ON e.ManagerId = et.Id
            )
            SELECT Id, ManagerId, Name
            FROM employee_tree;
            ";

        var employees = await _connection.QueryAsync<Employee>(
            sql,
            new { RootId = rootId }
        );

        return employees.ToList();
    }
}
