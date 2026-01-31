using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Company.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        // Basic in-memory Employees storage (demo CRUD)
        private static List<string> Employees = new List<string>();

        // GET: api/employees
        [HttpGet]
        public IActionResult GetEmployees()
        {
            return Ok(Employees);
        }

        // POST: api/employees
        [HttpPost]
        public IActionResult AddEmployee([FromBody] string name)
        {
            Employees.Add(name);
            return Ok("Employee added");
        }
    }
}

