using FinalProjectFlightManagement.Modules.Airline.Dto;
using FinalProjectFlightManagement.Modules.Airline.Dtos;
using FinalProjectFlightManagement.Shared.Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProjectFlightManagement.Modules.Airline
{
    [ApiController]
    [Route("api/airline")]
    public class AirlineController : ControllerBase
    {
        private readonly IAirlineService _airlineService;

        public AirlineController(IAirlineService airlineService)
        {
            _airlineService = airlineService;
        }

        // GET api/airline
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var airlines = await _airlineService.GetAllAsync();
            return Ok(ApiResponse<IEnumerable<AirlineDto>>.Ok(airlines));
        }

        // GET api/airline/{id}
        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var airline = await _airlineService.GetByIdAsync(id);
            if (airline == null)
                return NotFound(ApiResponse<object>.Fail($"Airline {id} not found."));
            return Ok(ApiResponse<AirlineDto>.Ok(airline));
        }

        // POST api/airline  — Admin only
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAirlineDto dto)
        {
            var created = await _airlineService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById),
                new { id = created.AirlineId },
                ApiResponse<AirlineDto>.Ok(created, "Airline created successfully."));
        }

        // PUT api/airline/{id}  — Admin only
        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateAirlineDto dto)
        {
            var updated = await _airlineService.UpdateAsync(id, dto);
            if (updated == null)
                return NotFound(ApiResponse<object>.Fail($"Airline {id} not found."));

            return Ok(ApiResponse<AirlineDto>.Ok(updated, "Airline updated successfully."));
        }

        // DELETE api/airline/{id}  — Admin only
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool success = await _airlineService.DeleteAsync(id);
            if (!success)
                return NotFound(ApiResponse<object>.Fail($"Airline {id} not found."));

            return Ok(ApiResponse<object>.Ok(null!, "Airline deleted successfully."));
        }
    }
}