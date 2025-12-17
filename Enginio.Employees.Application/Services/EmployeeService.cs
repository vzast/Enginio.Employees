using Enginio.Employees.Application.Interfaces;
using Enginio.Employees.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enginio.Employees.Application.Services;

public class EmployeeService(IEmployeeRepository repository) : IEmployeeService
{

    public async Task<Employee?> GetEmployeeTreeAsync(int rootId)
    {
        var employees = await repository.GetEmployeeTreeAsync(rootId);

        if (employees.Count == 0)
            return null;

        return BuildTree(employees, rootId);
    }

    private static Employee BuildTree(List<Employee> employees, int rootId)
    {
        var lookup = employees.ToDictionary(e => e.Id);

        foreach (var emp in employees)
        {
            if (emp.ManagerId.HasValue &&
                lookup.TryGetValue(emp.ManagerId.Value, out var manager))
            {
                manager.Subordinates.Add(emp);
            }
        }

        return lookup[rootId];
    }
}