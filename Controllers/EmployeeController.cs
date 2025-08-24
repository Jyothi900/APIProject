using APIProject.DTOs;
using APIProject.Models;
using APIProject.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace APIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _employeeService;

        public EmployeeController(EmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        [HttpGet]
        [Authorize(Roles = "User,Admin")]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            return Ok(await _employeeService.GetAllAsync());
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "User,Admin")]
        public async Task<ActionResult<Employee>> GetEmployee(string id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee == null) return NotFound();
            return Ok(employee);
        }

      
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> CreateEmployee([FromBody] EmployeeDto dto)
        {
            var employee = new Employee
            {
                EmpName = dto.EmpName,
                Email = dto.Email,
                Salary = dto.Salary,
                CompanyId =  dto.CompanyId.ToString()
            };

            var newEmployee = await _employeeService.AddAsync(employee); 
            return Ok(newEmployee); 
        }

      
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UpdateEmployee(string id, [FromBody] EmployeeDto dto)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee == null) return NotFound();

            employee.EmpName = dto.EmpName;
            employee.Email = dto.Email;
            employee.Salary = dto.Salary;
            employee.CompanyId = dto.CompanyId.ToString();

            await _employeeService.UpdateAsync(employee);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteEmployee(string id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee == null) return NotFound();

            await _employeeService.DeleteAsync(id);
            return NoContent();
        }
        [HttpGet("search")]
        [Authorize(Roles = "Admin,User,Manager")]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> Search(string name)
        {
            var employees = await _employeeService.SearchByNameAsync(name);

            if (!employees.Any())
                return NotFound("No employees found.");

            var dtos = employees.Select(e => new EmployeeDto
            {
                EmpName = e.EmpName,
                Email = e.Email,
                Salary = e.Salary,
                CompanyId = e.CompanyId
            });

            return Ok(dtos);
        }
        [HttpGet("count")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<ActionResult<int>> GetEmployeeCount()
        {
            var count = await _employeeService.CountAsync();
            return Ok(count);
        }

    }
}
