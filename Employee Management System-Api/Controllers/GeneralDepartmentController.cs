using Employee_Management_System_Core.DTO.GeneralDepartmentDTO;
using Employee_Management_System_Core.ServiceContract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneralDepartmentController : ControllerBase
    {
        private readonly ILogger<GeneralDepartmentController> _logger;
        private readonly IGenealDepartmentService _generalDepartmentService;
        public GeneralDepartmentController(ILogger<GeneralDepartmentController> logger , IGenealDepartmentService generalDepartmentService)
        {
            _logger=logger;
            _generalDepartmentService=generalDepartmentService;
        }

        [HttpGet("GetGeneralDepartments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<GeneralDepartmentResponse>>> GetAllGeneralDepartments()
        {
            try
            {
                var generalDepartments = await _generalDepartmentService.GetAllGeneralDepartmentAsync();
                if (generalDepartments == null || !generalDepartments.Any())
                {
                    _logger.LogWarning("No general departments found.");
                    return NotFound("No general departments found.");
                }
                return Ok(generalDepartments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving general departments.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpGet("ById/{generalDepartmentId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<GeneralDepartmentResponse>> GetById(Guid generalDepartmentId)
        {
            if (generalDepartmentId == Guid.Empty)
                return BadRequest("General Department ID cannot be empty.");
            try
            {
                var generalDepartment = await _generalDepartmentService.GetGeneralDepartmentyIdAsync(generalDepartmentId);
                if (generalDepartment == null)
                {
                    _logger.LogWarning($"General Department with ID {generalDepartmentId} not found.");
                    return NotFound($"General Department with ID {generalDepartmentId} not found.");
                }
                return Ok(generalDepartment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving general department.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpPost("CreateGeneralDepartment")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<GeneralDepartmentResponse>> CreateGeneralDepartment([FromBody] GeneralDepartmentAddRequest? request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.name))
                return BadRequest("Invalid general department data.");

            try
            {
                var createdGeneralDepartment = await _generalDepartmentService.CreateGeneralDepartmentAsync(request);
                if(createdGeneralDepartment == null)
                {
                    _logger.LogError("Failed to create general department.");
                    return StatusCode(500, "Failed to create general department.");
                }
                return CreatedAtAction(nameof(GetById), new { generalDepartmentId = createdGeneralDepartment.Id }, createdGeneralDepartment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating general department.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpPut("UpdateGeneralDepartment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<GeneralDepartmentResponse>> UpdateGeneralDepartment([FromBody] GeneralDepartmentUpdateRequest? updateRequest)
        {
            if (updateRequest == null || updateRequest.Id == Guid.Empty)
                return BadRequest("Invalid update data.");

            try
            {
                var existing = await _generalDepartmentService.GetGeneralDepartmentyIdAsync(updateRequest.Id);
                if (existing == null)
                {
                    _logger.LogWarning($"General department with ID {updateRequest.Id} not found.");
                    return NotFound($"General department with ID {updateRequest.Id} not found.");
                }

                var updatedGeneralDepartment = await _generalDepartmentService.UpdateGeneralDepartmentAsync(updateRequest);
                return Ok(updatedGeneralDepartment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating general department.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
        [HttpDelete("DeleteGeneralDepartment/{generalDepartmentId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteGeneralDepartment(Guid generalDepartmentId)
        {
            if (generalDepartmentId == Guid.Empty)
                return BadRequest("General Department ID cannot be empty.");
            try
            {
                var isDeleted = await _generalDepartmentService.DeleteGeneralDepartmentAsync(generalDepartmentId);
                if (!isDeleted)
                {
                    _logger.LogWarning($"General Department with ID {generalDepartmentId} not found for deletion.");
                    return NotFound($"General Department with ID {generalDepartmentId} not found.");
                }
                return Ok($"General Department with ID {generalDepartmentId} deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting general department.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }



        [HttpGet("CheckNameExists")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> CheckNameExists(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new { Message = "Name  is required." });
            try
            {
                var exists = await _generalDepartmentService.CheckNameExistsAsync(name.Trim());

                return Ok(new
                {
                    Name = name.Trim(),
                    Exists = exists,
                    Message = exists ? "Name already exists." : "Name is available."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking name existence.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
