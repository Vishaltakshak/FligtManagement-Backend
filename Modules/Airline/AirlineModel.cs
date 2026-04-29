using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProjectFlightManagement.Modules.Model
{
    public class AirLine
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AirlineId { get; set; }
        [Required]
        public string AirlineName { get; set; } = string.Empty;
        [Required]
        public string IataCode { get; set; } = string.Empty;
        public ICollection<Flight> Flights { get; set; }
    }
        

    
}