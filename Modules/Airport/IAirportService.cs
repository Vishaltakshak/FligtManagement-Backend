using FinalProjectFlightManagement.Modules.Airport.Dtos;

namespace FinalProjectFlightManagement.Modules.Airport
{
    public interface IAirportService
    {
        Task<IEnumerable<AirportDto>> GetAllAsync();
        Task<AirportDto?> GetByIdAsync(int id);
        Task<AirportDto> CreateAsync(CreateAirportDto dto);
        Task<AirportDto?> UpdateAsync(int id, CreateAirportDto dto);
        Task<bool> DeleteAsync(int id);
    }
}