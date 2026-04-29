using FinalProjectFlightManagement.Modules.Airport.Dtos;
using FinalProjectFlightManagement.Shared.Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProjectFlightManagement.Modules.Airport
{
    [ApiController]
    [Route("api/airport")]
    public class AirportController : ControllerBase
    {
        private readonly IAirportService _airportService;

        public AirportController(IAirportService airportService)
        {
            _airportService = airportService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var airports = await _airportService.GetAllAsync();
        
            return Ok(ApiResponse<IEnumerable<AirportDto>>.Ok(airports));
        }

        // GET api/airport/{id}
        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var airport = await _airportService.GetByIdAsync(id);
            if (airport == null)
                return NotFound(ApiResponse<object>.Fail($"Airport {id} not found."));

            return Ok(ApiResponse<AirportDto>.Ok(airport));
        }

        // POST api/airport  — Admin only
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAirportDto dto)
        {
            var created = await _airportService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById),
                new { id = created.AirportId },
                ApiResponse<AirportDto>.Ok(created, "Airport created successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateAirportDto dto)
        {
            var updated = await _airportService.UpdateAsync(id, dto);
            if (updated == null)
                return NotFound(ApiResponse<object>.Fail($"Airport {id} not found."));

            return Ok(ApiResponse<AirportDto>.Ok(updated, "Airport updated successfully."));
        }

        // DELETE api/airport/{id}  — Admin only
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool success = await _airportService.DeleteAsync(id);
            if (!success)
                return NotFound(ApiResponse<object>.Fail($"Airport {id} not found."));

            return Ok(ApiResponse<object>.Ok(null!, "Airport deleted successfully."));
        }
    }
}