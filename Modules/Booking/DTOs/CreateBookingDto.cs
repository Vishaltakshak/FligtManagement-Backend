using System.ComponentModel.DataAnnotations;

namespace FinalProjectFlightManagement.Modules.Booking.Dtos{
    public class CreateBookingDto{
        [Required]
        public int FlightId{get; set;}
        [Required]
        [MinLength(1, ErrorMessage = "At least one passenger is required.")]
        public List<PassengerRequestDto> Passengers { get; set; } = new List<PassengerRequestDto>();
    }
}