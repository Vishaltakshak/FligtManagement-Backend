using System.ComponentModel.DataAnnotations;

namespace FinalProjectFlightManagement.Modules.Model
{
    public enum SeatClass { Economy, Business, First }
    public class Seat
    {
        [Key]
        public int SeatId { get; set; }
        [Required]
        public int FlightId { get; set; }
        public Flight Flight { get; set; }
        [Required]
        public string SeatNumber { get; set; }
        [Required]
        public SeatClass Class { get; set; } = SeatClass.Economy;
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; } = true;
        
        public Ticket Ticket{ get; set; }
    }
}
