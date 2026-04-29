using System.ComponentModel.DataAnnotations;
using FinalProjectFlightManagement.Modules.Model;
namespace FinalProjectFlightManagement.Modules.Flight.Dtos{
    public class UpdateStatusDto{
        [Required]
        public FlightStatus Status{get; set;} = FlightStatus.Scheduled;
    }
}
// request DTO for updating flight status (put/api/flight/{id}/status)