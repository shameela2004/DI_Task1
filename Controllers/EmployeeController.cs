using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DI_Task.Interfaces;
using DI_Task.Models;

using DI_Task.Services;

namespace DI_Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            var employees = _employeeService.GetAllEmployees();
            return Ok(employees);
        }
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = _employeeService.GetEmployeeById(id);
            if (employee == null)
                return NotFound();
            return Ok(employee);
        }
        [HttpPost]
        public IActionResult AddEmployee(Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _employeeService.AddEmployee(employee);
            return Ok("Employee Added Successfully");
        }
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id ,Employee employee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _employeeService.UpdateEmployee(id, employee);
            return Ok("Employee Updated Successfully");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            _employeeService.DeleteEmployee(id);
            return Ok("Employee Deleted Successfully");
        }

    }
}
