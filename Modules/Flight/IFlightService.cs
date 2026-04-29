using FinalProjectFlightManagement.Modules.Flight.Dtos;
using FinalProjectFlightManagement.Modules.Model;
using FinalProjectFlightManagement.Modules.Seat.Dtos;

namespace FinalProjectFlightManagement.Modules.Flight
{
    public interface IFlightService
    {
        Task<IEnumerable<FlightDto>> GetAllFlightsAsync();
        Task<FlightDto?> GetFlightByIdAsync(int flightId);
        Task<IEnumerable<FlightDto>> SearchFlightsAsync(FlightSearchQueryDto query);
        Task<IEnumerable<FlightDto>> GetFlightsByStatusAsync(FlightStatus status);
        Task<FlightDto> CreateFlightAsync(CreateFlightDto dto);
        Task<FlightDto> UpdateFlightAsync(int flightId, UpdateFlightDto dto);
        Task<bool> UpdateFlightStatusAsync(int flightId, UpdateStatusDto dto);
        Task<bool> DeleteFlightAsync(int flightId);
        Task<IEnumerable<SeatDto>> GetAvailableSeatsAsync(int flightId);
    }
}
