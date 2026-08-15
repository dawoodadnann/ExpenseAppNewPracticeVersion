using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Expense_APP_Practice_New.Data;
using Expense_APP_Practice_New.Services;
using Expense_APP_Practice_New.Models;

namespace Expense_APP_Practice_New.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _service;

        public EmployeeController(EmployeeService service) {
            _service = service;
        }

        [HttpPost]
        public IActionResult CreateEmployee(Employee emp)
        {
            _service.AddEmployee(emp);
            return Ok();
        }
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var allEmployees = _service.GetAllEmployees();
            return Ok(allEmployees);
        }
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var emp = _service.GetEmpById(id);
            return Ok(emp);
        }
        [HttpPut]
        public IActionResult UpdateEmployee(Employee emp)
        {
            _service.UpdateEmp(emp);
            return Ok();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            _service.DeleteEmp(id);
            return Ok();
        }
        

    }
}
