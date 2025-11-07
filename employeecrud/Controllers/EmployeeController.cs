using employeecrud.Models;
using employeecrud.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace employeecrud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeService _employeeService;
        public EmployeeController(IEmployeService employeeService)
        {
            _employeeService = employeeService;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var employees = _employeeService.GetAll();
            return Ok(employees);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var employee = _employeeService.GetById(id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);

        }
        [HttpPost]
        public IActionResult Add(Employee employee)
        {
            _employeeService.Add(employee);
            return Ok(employee);
        }
        [HttpPut]
        public IActionResult Update(Employee employee)
        {
            var existing = _employeeService.GetById(employee.Id);
            if (existing == null)
            {
                return NotFound();
            }
            _employeeService.Update(employee);
            return Ok(employee);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _employeeService.GetById(id);
            if (existing == null)
            {
                return NotFound();
            }
            _employeeService.Delete(id);
            return Ok();
        }
    }
}

