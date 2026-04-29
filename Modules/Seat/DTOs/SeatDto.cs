namespace FinalProjectFlightManagement.Modules.Seat.Dtos
{
    public class SeatDto
    {
        public int SeatId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public decimal Price { get; set; }      
        public bool IsAvailable { get; set; }
        public int FlightId { get; set; }
    }
}
