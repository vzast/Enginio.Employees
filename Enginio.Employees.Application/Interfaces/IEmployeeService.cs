using Enginio.Employees.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Enginio.Employees.Application.Interfaces;

public interface IEmployeeService
{
    Task<Employee?> GetEmployeeTreeAsync(int employeeId);
}
