using System.ComponentModel.DataAnnotations;
namespace FinalProjectFlightManagement.Modules.Flight.Dtos{
    public class CreateFlightDto{
        [Required]
        [StringLength(100)]
        public string FlightName{get; set;} = string.Empty;
        [Required]
        public string FlightNumber {get; set;} = string.Empty;
        [Required]
        public int AirlineId{get; set;}
        [Required]
        public int SourceAirportId{get; set;}
        [Required]
        public int DestinationAirportId{get;set;}
        [Required]
        public DateTime DepartureTime{get; set;}
        [Required]
        public DateTime ArrivalTime{get; set;}
        [Required]
        public int TotalSeats{get; set;}
        [Required]
        public int EconomySeats{get; set;}
        [Required]
        public int BusinessSeats{get; set;}
        [Required]
        public int FirstClassSeats{get; set;}
        [Required]
        public decimal EconomyPrice{get;set;}
        [Required]
        public decimal BusinessPrice{get;set;}
        [Required]
        public decimal FirstClassPrice{get;set;}
        
    }
}
// request DTO for creating flight (post/api/flight)