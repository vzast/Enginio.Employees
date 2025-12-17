using Enginio.Employees.Application.Interfaces;
using Enginio.Employees.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Enginio.Employees.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class EmployeeController(IEmployeeService service) : ControllerBase
    {

        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployee([FromRoute] int id)
        {
            var employee = await service.GetEmployeeTreeAsync(id);

            if (employee == null)
                return NotFound();

            return Ok(employee);
        }
    }
}
