using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProjectFlightManagement.Modules.Model
{
    public enum FlightStatus
    {
        Scheduled,
        Delayed,
        Cancelled,
        Departed,
        Arrived
    }
    public class Flight
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FlightId { get; set; }
        [Required]
        public string FlightName { get; set; }
        public string FlightNumber { get; set; }
        public FlightStatus Status { get; set; } = FlightStatus.Scheduled;
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public int DestinationAirportId { get; set; }
        public int AirlineId { get; set; }
       
        public AirLine Airline { get; set; }
        [ForeignKey("DestinationAirportId")]
        public Airport DestinationAirport { get; set; }
        public int SourceAirportId { get; set; }
        [ForeignKey("SourceAirportId")]
        public Airport SourceAirport { get; set; }
        public int TotalSeats { get; set; }
        public ICollection<Booking> Bookings { get; set; }
        public ICollection<Seat> Seats { get; set; }

    }
}