using System.ComponentModel.DataAnnotations;
namespace FinalProjectFlightManagement.Modules.Airport.Dtos{
    public class CreateAirportDto{
        [Required]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Airport name must be between 2 and 100 characters.")]
        public string AirportName{get; set;} = string.Empty;
        [Required]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City name must be between 2 and 100 characters.")]
        public string City{get; set;} = string.Empty;
        [Required]
        public string IataCode{get; set;} = string.Empty;
    }
}