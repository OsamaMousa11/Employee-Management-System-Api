using Employee_Management_System_Core.DTO.BranchsDto;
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

        [HttpGet("CreateBranch")]
        public async Task 
    }
}
