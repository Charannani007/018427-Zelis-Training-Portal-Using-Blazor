using EmployeeLibrary.Models;
using EmployeeLibrary.Repos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        IEmployeeRepo employeeRepo;
        public EmployeeController(IEmployeeRepo repo)
        {
            employeeRepo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            List<Employee> employees = await employeeRepo.GetAllEmployeesAsync();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                Employee employee = await employeeRepo.GetEmployeeAsync(id);
                return Ok(employee);
            }
            catch (EmployeeException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("{token}")]
       
        public async Task<IActionResult> Post(string token, Employee employee)
        {
            try
            {
                
                await employeeRepo.NewEmployeeAsync(employee);
                HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5170/traineeSvc/") };
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                await client.PostAsJsonAsync("Employee", new { employee.EmpId });
                return Created($"/api/employee/{employee.EmpId}", employee);
            }
            catch (EmployeeException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Employee employee)
        {
            try
            {
                await employeeRepo.UpdateEmployeeAsync(id, employee);
                return Ok(employee);
            }
            catch (EmployeeException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await employeeRepo.DeleteEmployeeAsync(id);
                return Ok("Employee Deleted");
            }
            catch (EmployeeException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
