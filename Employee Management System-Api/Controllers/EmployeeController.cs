using Employee_Management_System_Core.DTO.EmployeeDTO;
using Employee_Management_System_Core.Service;
using Employee_Management_System_Core.ServiceContract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ILogger<EmployeeController> _logger;
        private readonly IEmployeeService _employeeService;
        private readonly IEmployeeExportService _employeeExportService;

        public EmployeeController(ILogger<EmployeeController> logger , IEmployeeService employeeService , IEmployeeExportService employeeExportService)
        {
            _logger = logger;
            _employeeService = employeeService;
            _employeeExportService = employeeExportService;
        }

        [HttpGet("GetEmployees")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<EmployeeResponse>>> GetAllEmployees()
        {
            try
            {
                var employees = await _employeeService.GetAllEmployeesAsync();
                if (employees == null || !employees.Any())
                {
                    _logger.LogWarning("No employees found.");
                    return NotFound("No employees found.");
                }
                return Ok(employees);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employees.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpGet("ById/{employeeId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmployeeResponse>> GetById(Guid employeeId)
        {
            if (employeeId == Guid.Empty)
                return BadRequest("Employee ID cannot be empty.");
            try
            {
                var employee = await _employeeService.GetEmployeeByIdAsync(employeeId);
                if (employee == null)
                {
                    _logger.LogWarning($"Employee with ID {employeeId} not found.");
                    return NotFound($"Employee with ID {employeeId} not found.");
                }
                return Ok(employee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving employee.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpPost("AddEmployee")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<EmployeeResponse>> AddEmployee([FromBody] EmployeeAddRequest employeeRequest)
        {
            if (employeeRequest == null)
                return BadRequest("Employee data is required.");
            try
            {
                var createdEmployee = await _employeeService.CreateEmployeeAsync(employeeRequest);
                return CreatedAtAction(nameof(GetById), new { employeeId = createdEmployee.Id }, createdEmployee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding employee.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpPut("UpdateEmployee")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public  async Task<ActionResult<EmployeeResponse>> UpdateEmployee([FromBody] EmployeeUpdateRequest employeeRequest)
        {
            if (employeeRequest == null || employeeRequest.Id == Guid.Empty)
                return BadRequest("Valid employee data is required.");
            try
            {
                var updatedEmployee = await _employeeService.UpdateEmployeeAsync(employeeRequest);
                if (updatedEmployee == null)
                {
                    _logger.LogWarning($"Employee with ID {employeeRequest.Id} not found.");
                    return NotFound($"Employee with ID {employeeRequest.Id} not found.");
                }
                return Ok(updatedEmployee);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating employee.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
        [HttpDelete("DeleteEmployee/{employeeId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteEmployee(Guid employeeId)
        {
            if (employeeId == Guid.Empty)
                return BadRequest("Employee ID cannot be empty.");
            try
            {
                var isDeleted = await _employeeService.DeleteEmployeeAsync(employeeId);
                if (!isDeleted)
                {
                    _logger.LogWarning($"Employee with ID {employeeId} not found.");
                    return NotFound($"Employee with ID {employeeId} not found.");
                }
                return Ok($"Employee with ID {employeeId} has been deleted.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee.");
                return StatusCode(500, "An unexpected error occurred.");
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





        /////////
        ///
        [HttpGet("ExportEmployees")]
        public async Task<IActionResult> ExportEmployees([FromQuery] string format = "pdf")
        {
            var employees = await _employeeService.GetAllEmployeesAsync();

            if (employees == null || !employees.Any())
                return NotFound("No employees found.");

            byte[] fileBytes;
            string contentType;
            string fileName;

            format = format.ToLower();

            switch (format)
            {
                case "excel":
                case "xlsx":
                    fileBytes = await _employeeExportService.ExportEmployeesToExcelAsync(employees);
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    fileName = "Employees.xlsx";
                    break;

                case "csv":
                    fileBytes = await _employeeExportService.ExportEmployeesToCsvAsync(employees);
                    contentType = "text/csv";
                    fileName = "Employees.csv";
                    break;

                default:
                    fileBytes = await _employeeExportService.ExportEmployeesToPdfAsync(employees);
                    contentType = "application/pdf";
                    fileName = "Employees.pdf";
                    break;
            }

            return File(fileBytes, contentType, fileName);
        }





    }
}
