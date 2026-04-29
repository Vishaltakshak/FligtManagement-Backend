using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProjectFlightManagement.Modules.Model
{
    public enum BookingStatus { Confirmed, Cancelled, PendingPayment }
    public class  Booking
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int FlightId { get; set; }
        public Flight Flight { get; set; }
        public DateTime BookingDate { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Confirmed;
         [Column(TypeName = "decimal(18,2)")]
        public decimal TotalFare{get; set;}
        public DateTime CreatedAt{get; set;} = DateTime.UtcNow;
        public ICollection<Passenger> Passengers { get; set; }
        public ICollection<Ticket> Tickets { get; set; } 


    }
}