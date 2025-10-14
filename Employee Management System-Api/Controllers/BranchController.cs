using Employee_Management_System_Core.DTO.BranchsDto;
using Employee_Management_System_Core.DTO.BranchsDTO;
using Employee_Management_System_Core.Service;
using Employee_Management_System_Core.ServiceContract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {  private readonly ILogger<BranchController> _logger;
        private readonly IBranchService _branchService;
        public BranchController(IBranchService branchService , ILogger<BranchController> logger)
        {
            _branchService = branchService;
            _logger = logger;
        }

        [HttpGet("GetBranches")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<BranchResponse>>> GetAllBranches()
        {
            try
            {
                var branches = await _branchService.GetAllBranchesAsync();
                if (branches == null || !branches.Any())
                {
                    _logger.LogWarning("No branches found.");
                    return NotFound("No branches found.");
                }
                return Ok(branches);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving branches.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpGet("ById/{branchId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BranchResponse>> GetById(Guid branchId)
        {
            if (branchId == Guid.Empty)
                return BadRequest("Branch ID cannot be empty.");
            try
            {
                var branch = await _branchService.GetBranchByIdAsync(branchId);
                if (branch == null)
                {
                    _logger.LogWarning($"Branch with ID {branchId} not found.");
                    return NotFound($"Branch with ID {branchId} not found.");
                }
                return Ok(branch);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving branch.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpPost("CreateBranch")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task  <ActionResult<BranchResponse>>CreateBranch([FromBody] BranchAddRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name) || request.DepartmentId == Guid.Empty)
                return BadRequest("Invalid branch data.");
            try
            {
              
 
                var createdBranch = await _branchService.CreateBranchAsync(request);
                if (createdBranch == null)
                {
                    _logger.LogError("Failed to create branch.");
                    return StatusCode(500, "Failed to create the branch.");
                }
                return CreatedAtAction(nameof(GetById), new { branchId = createdBranch.Id }, createdBranch);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating branch.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }


        [HttpPut("UpdateBranch")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BranchResponse>> UpdateBranch([FromBody] BranchUpdateRequest updateRequest)
        {
            if (updateRequest == null || updateRequest.Id == Guid.Empty || string.IsNullOrWhiteSpace(updateRequest.Name) || updateRequest.DepartmentId == Guid.Empty)
                return BadRequest("Invalid branch data.");
            try
            {
                var existingBranch = await _branchService.GetBranchByIdAsync(updateRequest.Id);
                if (existingBranch == null)
                {
                    _logger.LogWarning($"Branch with ID {updateRequest.Id} not found.");
                    return NotFound($"Branch with ID {updateRequest.Id} not found.");
                }
                var updatedBranch = await _branchService.UpdateBranchAsync(updateRequest);
                return Ok(updatedBranch);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating branch.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpDelete("DeleteBranch/{branchId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteBranch(Guid branchId)
        {
            if (branchId == Guid.Empty)
                return BadRequest("Branch ID cannot be empty.");
            try
            {
                var existingBranch = await _branchService.GetBranchByIdAsync(branchId);
                if (existingBranch == null)
                {
                    _logger.LogWarning($"Branch with ID {branchId} not found.");
                    return NotFound($"Branch with ID {branchId} not found.");
                }
                var result = await _branchService.DeleteBranchAsync(branchId);
                if (!result)
                {
                    _logger.LogError($"Failed to delete branch with ID {branchId}.");
                    return StatusCode(500, "Failed to delete the branch.");
                }
                return Ok($"Branch with ID {branchId} deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting branch.");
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
                var exists = await _branchService.CheckNameExistsAsync(name.Trim());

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
