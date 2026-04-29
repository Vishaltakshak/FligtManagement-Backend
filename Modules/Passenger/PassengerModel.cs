using System.ComponentModel.DataAnnotations;

namespace FinalProjectFlightManagement.Modules.Model
{
    public enum PassengerType
    {
        Adult,
        Child,
        Infant
    }
    public enum Gender
    {
        Male,
        Female,
        Other
    }
    public class Passenger
    {
        [Key]
        public int PassengerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public PassengerType Type { get; set; } = PassengerType.Adult;
        public Gender Gender { get; set; } = Gender.Male;
        public int BookingId { get; set; }

        public Booking Booking { get; set; }
        public ICollection <Ticket> Ticket { get; set; }
       
        
    }
}