
using Employee_Management_System_Core.DTO.CountryDTO;
using Employee_Management_System_Core.Service;
using Employee_Management_System_Core.ServiceContract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_Management_System_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ILogger<CountryController> _logger;
        private readonly ICountryService _countryService;
        public CountryController(ILogger<CountryController> logger , ICountryService countryService)
        {
            _logger = logger;
            _countryService = countryService;
        }

        [HttpGet("GetCountries")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<CountryResponse>>> GetAllCountries()
        {
            try
            {
                var countries = await _countryService.GetAllCountriesAsync();
                if (countries == null || !countries.Any())
                {
                    _logger.LogWarning("No countries found.");
                    return NotFound("No countries found.");
                }
                return Ok(countries);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving countries.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpGet("ById/{countryId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CountryResponse>> GetById(Guid countryId)
        {
            if (countryId == Guid.Empty)
                return BadRequest("Country ID cannot be empty.");
            try
            {
                var country = await _countryService.GetCountyByIdAsync(countryId);
                if (country == null)
                {
                    _logger.LogWarning($"Country with ID {countryId} not found.");
                    return NotFound($"Country with ID {countryId} not found.");
                }
                return Ok(country);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving country with ID {countryId}.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpPost("AddCountry")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CountryResponse>> AddCountry([FromBody] CountryAddRequest request)
        {
            if (request == null)
                return BadRequest("Request body cannot be null.");
            try
            {
                var createdCountry = await _countryService.CreateCountryAsync(request);
                return CreatedAtAction(nameof(GetById), new { countryId = createdCountry.Id }, createdCountry);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating country.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpPut("UpdateCountry")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CountryResponse>> UpdateCountry([FromBody] CountryUpdateRequest updateRequest)
        {
            if (updateRequest == null)
                return BadRequest("Update request cannot be null.");
            try
            {
                var updatedCountry = await _countryService.UpdateCountryAsync(updateRequest);
                if (updatedCountry == null)
                {
                    _logger.LogWarning($"Country with ID {updateRequest.Id} not found for update.");
                    return NotFound($"Country with ID {updateRequest.Id} not found.");
                }
                return Ok(updatedCountry);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating country with ID {updateRequest.Id}.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpDelete("DeleteCountry/{countryId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCountry(Guid countryId)
        {
            if (countryId == Guid.Empty)
                return BadRequest("Country ID cannot be empty.");
            try
            {
                var deleted = await _countryService.DeleteCountryAsync(countryId);
                if (!deleted)
                {
                    _logger.LogWarning($"Country with ID {countryId} not found for deletion.");
                    return NotFound($"Country with ID {countryId} not found.");
                }
                return Ok(new { message = $"Country with ID {countryId} deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting country with ID {countryId}.");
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
                var exists = await _countryService.CheckNameExistsAsync(name.Trim());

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
