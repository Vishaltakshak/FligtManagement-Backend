using FinalProjectFlightManagement.Modules.Airline.Dto;
using FinalProjectFlightManagement.Modules.Airline.Dtos;
using FinalProjectFlightManagement.Modules.Model;
using FinalProjectFlightManagement.Repository.Interface;

namespace FinalProjectFlightManagement.Modules.Airline
{
    public class AirlineService : IAirlineService
    {
        private readonly IGenericRepository<AirLine> _repo;

        public AirlineService(IGenericRepository<AirLine> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<AirlineDto>> GetAllAsync()
        {
            var airlines = await _repo.GetAllAsync();
            return airlines.Select(MapToDto);
        }

        public async Task<AirlineDto?> GetByIdAsync(int id)
        {
            var airline = await _repo.GetByIdAsync(id);
            return airline == null ? null : MapToDto(airline);
        }

        public async Task<AirlineDto> CreateAsync(CreateAirlineDto dto)
        {
            var airline = new AirLine
            {
                AirlineName = dto.AirLineName,
                IataCode    = dto.IataCode
            };
            var created = await _repo.AddAsync(airline);
            return MapToDto(created);
        }

        public async Task<AirlineDto?> UpdateAsync(int id, CreateAirlineDto dto)
        {
            var airline = await _repo.GetByIdAsync(id);
            if (airline == null) return null;

            airline.AirlineName = dto.AirLineName;
            airline.IataCode    = dto.IataCode;
            await _repo.UpdateAsync(airline);
            return MapToDto(airline);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }

        private static AirlineDto MapToDto(AirLine a)
        {
            return new AirlineDto
            {
                AirlineId       = a.AirlineId,
                AirlineName     = a.AirlineName,
                AirlineIataCode = a.IataCode,
                TotalFlights    = a.Flights?.Count ?? 0
            };
        }
    }
}