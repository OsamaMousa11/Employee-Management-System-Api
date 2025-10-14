using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.DTO.DepartmentDTO;
using Employee_Management_System_Core.ServiceContract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {

        private readonly ILogger<DepartmentController> _logger;
        private readonly IDepartmentService _employeeService;

public DepartmentController(ILogger<DepartmentController> logger, IDepartmentService employeeService)
        {
            _logger = logger;
            _employeeService = employeeService;
        }

        [HttpGet("GetDepatments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllDepartments()
        {
            try
            {
                var departments = await _employeeService.GetAllDepartmentAsync();
                if (departments == null || !departments.Any())
                {
                    _logger.LogWarning("No departments found.");
                    return NotFound(new { Message = "No departments found." });
                }
                return Ok(departments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving departments.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { Message = "An unexpected error occurred." });
            }
        }
        [HttpGet("ByDepartment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByDepartmentId([FromQuery] Guid departmentId)
        {
            if (departmentId == null)
                return BadRequest(new { Message = "Department id not null." });
            try
            {
                var department = await _employeeService.GetDepartmentyIdAsync(departmentId);
                if (department == null)
                {
                    _logger.LogWarning("Department with ID {DepartmentId} not found.", departmentId);
                    return NotFound(new { Message = $"Department with ID {departmentId} not found." });
                }
                return Ok(department);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving department with ID {DepartmentId}.", departmentId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { Message = "An unexpected error occurred." });
            }
        }
        [HttpDelete("DeleteDepartment/{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteDepartment([FromRoute] Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest(new { Message = "Department id is required." });
            try
            {
                var deleted = await _employeeService.DeleteDepartmentAsync(id);
                if (!deleted)
                {
                    _logger.LogWarning("Department with ID {DepartmentId} not found for deletion.", id);
                    return NotFound(new { Message = $"Department with ID {id} not found." });
                }
                return Ok(new { Message = "Department deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting department with ID {DepartmentId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { Message = "An unexpected error occurred." });
            }
        }
        [HttpPut("UpdateDepartment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DepartmentResponse>> UpdateDepartment([FromBody] DepartmentUpdateRequest request)
        {
            if (request == null || request.Id == Guid.Empty)
                return BadRequest(new { Message = "Invalid department data." });
            try
            {
                var updated = await _employeeService.UpdateDepartmentAsync(request);
                if (updated == null)
                {
                    _logger.LogWarning("Department with ID {DepartmentId} not found for update.", request.Id);
                    return NotFound(new { Message = $"Department with ID {request.Id} not found." });
                }
                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating department with ID {DepartmentId}.", request.Id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { Message = "An unexpected error occurred." });
            }
        }
        [HttpPost("AddDepartment")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddDepartment([FromBody] DepartmentAddRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
                return BadRequest(new { Message = "Invalid department data." });
            try
            {
                var created = await _employeeService.CreateDepartmentAsync(request);
                return CreatedAtAction(nameof(GetByDepartmentId), new { departmentId = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding new department.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { Message = "An unexpected error occurred." });
            }
        }


        [HttpGet("CheckNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CheckNameExists([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new { Message = "Name  is required." });

            try
            {
                var exists = await _employeeService.CheckNameExistsAsync(name.Trim());

                return Ok(new
                {
                    Name = name.Trim(),
                    Exists = exists,
                    Message = exists ? "Name already exists." : "Name is available."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking employee name existence.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { Message = "An unexpected error occurred." });
            }
        }

    }
}
