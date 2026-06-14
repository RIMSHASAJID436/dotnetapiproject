using Microsoft.AspNetCore.Mvc;

namespace NetApipro.Controllers
{
    [ApiController]
    [Route("api/employee")]
    public class EmployeeController : Controller
    {
        private static List<Employee> Employees = new List<Employee>();
        [HttpGet]
        public IActionResult Get() => Ok(Employees);

        [HttpPost]
        public IActionResult Post([FromBody] Employee emp)
        {
            emp.Id = Employees.Count + 1;
            Employees.Add(emp);
            return Ok(Employees);
        }
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Employee emp)
        {
            var employee = Employees.FirstOrDefault(e => e.Id == id);
            if (employee == null) return NotFound();
            employee.Name = emp.Name;
            employee.Position = emp.Position;
            employee.Department = emp.Department;
            employee.Salary = emp.Salary;
            return Ok(employee);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var employee = Employees.FirstOrDefault(e => e.Id == id);
            if (employee == null) return NotFound();
            Employees.Remove(employee);
            return Ok(Employees);
        }
    }
}
