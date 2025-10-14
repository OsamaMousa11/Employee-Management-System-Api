using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.DTO.TwonDto;
using Employee_Management_System_Core.DTO.TwonDTO;
using Employee_Management_System_Core.Service;
using Employee_Management_System_Core.ServiceContract;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TownController : ControllerBase
    {
        private readonly ILogger<TownController> _logger;
        private readonly ITwonService _townService;

        public TownController(ILogger<TownController> logger, ITwonService townService)
        {
            _logger = logger;
            _townService = townService;
        }


        [HttpGet("GetAllTowns")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<TwonResponse>>> GetAllTowns()
        {
            try
            {
                var towns = await _townService.GetAllTwonsAsync();

                if (towns == null || !towns.Any())
                {
                    _logger.LogWarning("No towns found.");
                    return NotFound("No towns found.");
                }

                return Ok(towns);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving towns.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }


        [HttpGet("ByTwon/{TwonId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TwonResponse>> GetByTwonId(Guid TwonId)
        {
            if (TwonId == Guid.Empty)
                return BadRequest("Twon ID cannot be empty.");

            try
            {
                var towns = await _townService.GetTwonByIdAsync(TwonId);
                if (towns == null)
                {
                    _logger.LogWarning("No towns found for City ID: {TwonId}", TwonId);
                    return NotFound($"No towns found for City ID: {TwonId}");
                }

                return Ok(towns);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving towns by city.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

    
        [HttpPost("CreateTWon")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TwonResponse>> CreateTWon([FromBody] TwonAddRequest request)
        {
           if(request == null)
                return BadRequest("Request body cannot be null.");

            try
            {
                var created = await _townService.CreateTwonAsync(request);

                if (created == null)
                    return BadRequest("Failed to create town.");

                return Ok(created);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating town.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        
        [HttpPut("UpdateTwon")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TwonResponse>> UpdateTown( [FromBody] TwonUpdateRequest request)
        {
            if (request == null)
                return BadRequest("Update request cannot be null.");

            try
            {
                var updated = await _townService.UpdateTwonAsync(request);
                if (updated == null)
                    return NotFound($"Town with ID {request.Id} not found.");

                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating town.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

   
        [HttpDelete("DeleteTwon/{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteTown(Guid id)
        {
            try
            {
                var isDeleted = await _townService.DeleteTwonAsync(id);
                if (!isDeleted)
                    return NotFound($"Town with ID {id} not found.");

                return Ok(new { message = $"Twon with ID {id} deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting town.");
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
                var exists = await _townService.CheckNameExistsAsync(name.Trim());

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
