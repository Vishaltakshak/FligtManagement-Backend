using FinalProjectFlightManagement.Modules.Model;

namespace FinalProjectFlightManagement.Repository.Interface
{
    public interface IFlightRepository: IGenericRepository<Flight>
    {
        Task<IEnumerable<Flight>> SearchFlightsAsync(string sourceCity, string destCity, DateTime date);
        Task<IEnumerable<Flight>> GetFlightsByStatusAsync(FlightStatus status);
        Task<Flight> GetFlightWithDetailsAsync(int FlightId);
        Task<IEnumerable<Seat>> GetAvailableSeatsAsync(int FlightId);
        Task GenerateSeatsForFlightAsync(int FlightId, int econmySeats, int businessSeats, int firstClassSeats, decimal econmyPrice, decimal businessPrice, decimal firstClassPrice);
        void DetachEntity(Flight entity);
    }
}