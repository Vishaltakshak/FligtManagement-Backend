using System.ComponentModel.DataAnnotations;
using FinalProjectFlightManagement.Modules.Model;

namespace FinalProjectFlightManagement.Modules.Booking.Dtos{
    public class PassengerRequestDto{
        [Required]
        public string FirstName {get; set;} = string.Empty;
        [Required]
        public string LastName {get; set;} = string.Empty;
        [Range(0, 100)]
        public int Age {get; set;}
        public PassengerType Type {get; set;} = PassengerType.Adult;
        public Gender Gender{get; set;} = Gender.Male;
        [Required]
        public int SeatId{get; set;}
    }
}
// request DTO for creating booking (post/api/booking)