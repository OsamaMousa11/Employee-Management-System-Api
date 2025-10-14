using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.Domain.IRepositoryContract;
using Employee_Management_System_Core.DTO.CityDTO;
using Employee_Management_System_Core.Service;
using Employee_Management_System_Core.ServiceContract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly ILogger<CityController> _logger;
        private readonly ICityService _cityService;
        public CityController(ICityService cityService, ILogger<CityController> logger)
        {
            _cityService=cityService;
            _logger=logger;
        }

        [HttpGet("GetCities")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<CityResponse>>> GetAllCities()
        {
            try
            {
                var cities = await _cityService.GetAllCitiedAsync();
                if (cities == null || !cities.Any())
                {
                    _logger.LogWarning("No cities found.");
                    return NotFound("No cities found.");
                }
                return Ok(cities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving cities.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpGet("ById/{cityId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CityResponse>> GetById(Guid cityId)
        {
            if (cityId == Guid.Empty)
                return BadRequest("City ID cannot be empty.");
            try
            {
                var city = await _cityService.GetCityByIdAsync(cityId);
                if (city == null)
                {
                    _logger.LogWarning($"City with ID {cityId} not found.");
                    return NotFound($"City with ID {cityId} not found.");
                }
                return Ok(city);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving city with ID {cityId}.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpPost("AddCity")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CityResponse>> AddCity([FromBody] CityAddRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Name))
                return BadRequest("Invalid city data.");
            try
            {
                var createdCity = await _cityService.CreateCityAsync(request);
                return CreatedAtAction(nameof(GetById), new { cityId = createdCity.Id }, createdCity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating city.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
        [HttpPut("UpdateCity")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CityResponse>> UpdateCity([FromBody] CityUpdateRequest request)
        {
            if (request == null || request.Id == Guid.Empty || string.IsNullOrWhiteSpace(request.Name))
                return BadRequest("Invalid city data.");
            try
            {
                var updatedCity = await _cityService.UpdateCityAsync(request);
                if (updatedCity == null)
                {
                    _logger.LogWarning($"City with ID {request.Id} not found for update.");
                    return NotFound($"City with ID {request.Id} not found.");
                }
                return Ok(updatedCity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating city with ID {request.Id}.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpDelete("DeleteCity/{cityId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCity(Guid cityId)
        {
            if (cityId == Guid.Empty)
                return BadRequest("City ID cannot be empty.");
            try
            {
                var deleted = await _cityService.DeleteCityAsync(cityId);
                if (!deleted)
                {
                    _logger.LogWarning($"City with ID {cityId} not found for deletion.");
                    return NotFound($"City with ID {cityId} not found.");
                }
                return Ok(new { message = $"City with ID {cityId} deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting city with ID {cityId}.");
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
                var exists = await _cityService.CheckNameExistsAsync(name.Trim());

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
