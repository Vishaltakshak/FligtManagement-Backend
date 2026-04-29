namespace FinalProjectFlightManagement.Modules.Booking.Dtos
{
    public class BookingResponseDto
    {
        public int BookingId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
        public decimal TotalFare { get; set; } 
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string SourceCity { get; set; } = string.Empty;     
        public string DestinationCity { get; set; } = string.Empty;
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public string AirlineName { get; set; } = string.Empty;
        public List<TicketDto> Tickets { get; set; } = new List<TicketDto>();
    }
}

