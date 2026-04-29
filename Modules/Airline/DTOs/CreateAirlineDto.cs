using System.ComponentModel.DataAnnotations;
namespace FinalProjectFlightManagement.Modules.Airline.Dto{
    public class CreateAirlineDto{
        [Required]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Airline name must be between 2 and 100 characters.")]
        public string AirLineName{get; set;} = string.Empty;
        [Required]
        public string IataCode{get; set;} = string.Empty;
    }
}