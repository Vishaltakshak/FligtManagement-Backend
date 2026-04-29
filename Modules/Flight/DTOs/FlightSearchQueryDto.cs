using System.ComponentModel.DataAnnotations;
namespace FinalProjectFlightManagement.Modules.Flight.Dtos{
    public class FlightSearchQueryDto{
        [Required]
        public string SourceCity{get; set;} = string.Empty;
        [Required]
        public string DestinationCity{get; set;} = string.Empty;
        [Required]
        public DateTime date{get; set;}
        public decimal? MaxPrice{get; set;}
    }
}

// request DTO for searching flights (get/api/flight/search)
