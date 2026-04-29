using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProjectFlightManagement.Modules.Model
{
    public class Ticket
    {
        public int TicketId { get; set; }
        public int BookingId { get; set; }
        public int PassengerId { get; set; }
        public Passenger Passenger { get; set; }
        public int SeatId { get; set; }
        public Seat Seat { get; set; }
        public string TicketNumber { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Fare { get; set; }
    }
}