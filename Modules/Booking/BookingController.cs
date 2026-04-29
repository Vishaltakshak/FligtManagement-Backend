using FinalProjectFlightManagement.Modules.Booking.Dtos;
using FinalProjectFlightManagement.Shared.Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProjectFlightManagement.Modules.Booking
{
    [ApiController]
    [Route("api/booking")]
    
    [Authorize]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        private int GetUserId()
        {
            var claim = User.FindFirst("userId")?.Value;
            return int.TryParse(claim, out var id) ? id : 0;
        }

        private bool IsAdmin() => User.IsInRole("Admin");

        // POST api/booking
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBookingDto dto)
        {
          
            var booking = await _bookingService.CreateBookingAsync(GetUserId(), dto);
          
            return CreatedAtAction(nameof(GetById),
                new { id = booking.BookingId },
                ApiResponse<BookingResponseDto>.Ok(booking, "Booking confirmed."));
        }

        // GET api/booking/my
        [HttpGet("my")]
        public async Task<IActionResult> GetMyBookings()
        {
            var bookings = await _bookingService.GetUserBookingsAsync(GetUserId());
            return Ok(ApiResponse<IEnumerable<BookingResponseDto>>.Ok(bookings));
        }

        // GET api/booking/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var booking = await _bookingService.GetBookingByIdAsync(id, GetUserId(), IsAdmin());
            if (booking == null)
                return NotFound(ApiResponse<object>.Fail($"Booking {id} not found."));

            return Ok(ApiResponse<BookingResponseDto>.Ok(booking));
        }

        // DELETE api/booking/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Cancel(int id)
        {
            bool success = await _bookingService.CancelBookingAsync(id, GetUserId(), IsAdmin());
            if (!success)
                return NotFound(ApiResponse<object>.Fail("Booking not found or already cancelled."));

            return Ok(ApiResponse<object>.Ok(null!, "Booking cancelled successfully."));
        }

        // GET api/booking  — Admin: all bookings
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            return Ok(ApiResponse<IEnumerable<BookingResponseDto>>.Ok(bookings));
        }
    }
}