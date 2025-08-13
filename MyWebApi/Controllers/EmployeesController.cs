using Microsoft.AspNetCore.Mvc;
using MyWebApi.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        // GET: api/<EmployeeesController>
        [HttpGet]
        public IEnumerable<Employee> Get()
        {
            return Employee.GetAllEmployees(); 
        }

        // GET api/<EmployeeesController>/5
        [HttpGet("{id}")]
        public Employee Get(int id)
        {
            return Employee.GetSingleEmployee(id);
        }

        // POST api/<EmployeeesController>
        [HttpPost]
        public void Post([FromBody] Employee employee)
        {
            Employee.Insert(employee);
        }

        // PUT api/<EmployeeesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Employee employee)
        {
            Employee.Update(employee);
        }

        // DELETE api/<EmployeeesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            Employee.Delete(id);
        }
    }
}
