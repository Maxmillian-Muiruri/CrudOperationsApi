using CrudOperationsApi.Data;
using CrudOperationsApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudOperationsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext appDbContext;

        public EmployeeController(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        //cretae employee

        [HttpPost]
        public async Task<ActionResult<List<Employee>>> AddEmployee(Employee newEmployee)
        {
           if(newEmployee != null)
            {
                appDbContext.Employees.Add(newEmployee);
                await appDbContext.SaveChangesAsync();
                return Ok(await appDbContext.Employees.ToListAsync());
            }
           return BadRequest("Employee is null");
        }

        //read All employees


        [HttpGet]
        public async Task<ActionResult<List<Employee>>> GetAllEmployees()
        {
            var employees = await appDbContext.Employees.ToListAsync();
            
                return Ok(employees);
            
        }

        // read single employee

        [HttpGet("{id:int}")]

        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var employee = await appDbContext.Employees.FirstOrDefaultAsync(e => e.Id == id);
            if (employee != null)
            {
                return Ok(employee);
            }
            return NotFound("Employee not found");
        }

        //update employee


        [HttpPut]
        public async Task<ActionResult<Employee>> UpdateEmployee(Employee updateEmployee)
        {
            if(updateEmployee != null)
            {
                var employee = await appDbContext.Employees.FirstOrDefaultAsync(e => e.Id == updateEmployee.Id);
                employee.Name = updateEmployee.Name;
                employee.age = updateEmployee.age;
                await appDbContext.SaveChangesAsync();

                return Ok(employee);

            }
            return BadRequest();

        }
        //Delete employee

        [HttpDelete("{id:int}")]

        public async Task<ActionResult<List<Employee>>> DeleteEmployee(int id)
        {
            var employee = await appDbContext.Employees.FirstOrDefaultAsync(e => e.Id == id);
            if (employee != null)
            {
                appDbContext.Employees.Remove(employee);
                await appDbContext.SaveChangesAsync();
                //return Ok(await appDbContext.Employees.ToListAsync());
            }
            return NotFound("Employee not found");
        }




    }
}
