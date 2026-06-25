using EMRespository.Interface;
using EMRespository.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace EmployeeManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController] 
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployee employeeRepository;

        public EmployeesController(IEmployee employeeRepository)
        {
            this.employeeRepository = employeeRepository;

        } 

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            try
            {
                return Ok(await employeeRepository.GetEmployees());
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,ex.Message);
            }
        }
        [HttpGet]
        [Route("{id:guid}")]
        public async Task<ActionResult<Employee>> GetEmployee(Guid id)
        {
            try
            {
                return Ok(await employeeRepository.GetEmployee(id));

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee(Employee employee)
        {
            try
            {
                if (employee == null)
                    return BadRequest();

                await employeeRepository.AddEmployee(employee);

                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [Authorize]
        [HttpPut]
        [Route("{id:guid}")]
        public async Task<ActionResult<Employee>> UpdateEmployee([FromRoute] Guid id, [FromBody] Employee employee)
        {
            try
            {

                await employeeRepository.UpdateEmployee(employee);
                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [Authorize]
        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<ActionResult<Employee>> DeleteEmployee(Guid id)
        {
            try
            {
                var employeeToDelete = employeeRepository.GetEmployee(id);

                if (employeeToDelete == null)
                {
                    return NotFound("Employee not found");
                }

                await employeeRepository.DeleteEmployee(id);

                return Ok("Employee deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
