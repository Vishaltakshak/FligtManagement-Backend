using FinalProjectFlightManagement.Modules.Model;
namespace FinalProjectFlightManagement.Modules.Flight.Dtos
{
    public class FlightDto
    {
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = string.Empty;   
        public string FlightName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public TimeSpan Duration { get; set; }

        public int AirlineId { get; set; }
        public string AirlineName { get; set; } = string.Empty;   
        public string AirlineIataCode { get; set; } = string.Empty;
        public int SourceAirportId { get; set; }
        public string SourceAirportName { get; set; } = string.Empty;
        public string SourceCity { get; set; } = string.Empty;
        public string SourceIataCode { get; set; } = string.Empty;

        public int DestinationAirportId { get; set; }
        public string DestinationAirportName { get; set; } = string.Empty;
        public string DestinationAirportCity { get; set; } = string.Empty;
        public string DestinationIataCode { get; set; } = string.Empty;

        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }

        public decimal? EconomyPrice { get; set; }
        public decimal? BusinessPrice { get; set; }
        public decimal? FirstClassPrice { get; set; }
    }
}


// response DTO for flight (get/api/flight/{id})
