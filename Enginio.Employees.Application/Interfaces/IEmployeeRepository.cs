using Enginio.Employees.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enginio.Employees.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetEmployeeTreeAsync(int employeeId);
}
