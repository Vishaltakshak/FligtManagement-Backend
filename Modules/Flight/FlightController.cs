using FinalProjectFlightManagement.Modules.Flight.Dtos;
using FinalProjectFlightManagement.Modules.Model;
using FinalProjectFlightManagement.Modules.Seat.Dtos;
using FinalProjectFlightManagement.Shared.Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProjectFlightManagement.Modules.Flight
{
    [ApiController]
    [Route("api/flight")]
    public class FlightController : ControllerBase
    {
        private readonly IFlightService _flightService;

        public FlightController(IFlightService flightService)
        {
            _flightService = flightService;
        }

        // GET api/flight
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {

            var flights = await _flightService.GetAllFlightsAsync();
            return Ok(ApiResponse<IEnumerable<FlightDto>>.Ok(flights));
        }
        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var flight = await _flightService.GetFlightByIdAsync(id);
            if (flight == null)
                return NotFound(ApiResponse<object>.Fail($"Flight {id} not found."));

            return Ok(ApiResponse<FlightDto>.Ok(flight));
        }


        [AllowAnonymous]
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] FlightSearchQueryDto query)
        {

            var results = await _flightService.SearchFlightsAsync(query);
            return Ok(ApiResponse<IEnumerable<FlightDto>>.Ok(results));
        }

        [AllowAnonymous]
        [HttpGet("status/{status}")]
        public async Task<IActionResult> GetByStatus(FlightStatus status)
        {
            var flights = await _flightService.GetFlightsByStatusAsync(status);
            return Ok(ApiResponse<IEnumerable<FlightDto>>.Ok(flights));
        }

        [AllowAnonymous]
        [HttpGet("{id:int}/seats")]
        public async Task<IActionResult> GetAvailableSeats(int id)
        {
            var seats = await _flightService.GetAvailableSeatsAsync(id);
            return Ok(ApiResponse<IEnumerable<SeatDto>>.Ok(seats));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFlightDto dto)
        {
            var created = await _flightService.CreateFlightAsync(dto);
            return CreatedAtAction(nameof(GetById),
                new { id = created.FlightId },
                ApiResponse<FlightDto>.Ok(created, "Flight created successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateFlightDto dto)
        {
            var updated = await _flightService.UpdateFlightAsync(id, dto);
            return Ok(ApiResponse<FlightDto>.Ok(updated, "Flight updated successfully."));
        }

        
        [Authorize(Roles = "Admin,Staff")]
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
        {
           
            bool success = await _flightService.UpdateFlightStatusAsync(id, dto);
            if (!success)
                return NotFound(ApiResponse<object>.Fail($"Flight {id} not found."));

            return Ok(ApiResponse<object>.Ok(null!, "Flight status updated successfully."));
        }

        
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool success = await _flightService.DeleteFlightAsync(id);
            if (!success)
                return NotFound(ApiResponse<object>.Fail($"Flight {id} not found."));

            return Ok(ApiResponse<object>.Ok(null!, "Flight deleted successfully."));
        }
    }
}