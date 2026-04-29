using FinalProjectFlightManagement.Modules.Airline.Dtos;
using FinalProjectFlightManagement.Modules.Airline.Dto;

namespace FinalProjectFlightManagement.Modules.Airline
{
    public interface IAirlineService
    {
        Task<IEnumerable<AirlineDto>> GetAllAsync();
        Task<AirlineDto?> GetByIdAsync(int id);
        Task<AirlineDto> CreateAsync(CreateAirlineDto dto);
        Task<AirlineDto?> UpdateAsync(int id, CreateAirlineDto dto);
        Task<bool> DeleteAsync(int id);
    }
}