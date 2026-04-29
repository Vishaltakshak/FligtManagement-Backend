using FinalProjectFlightManagement.Modules.Airport.Dtos;
using FinalProjectFlightManagement.Modules.Model;

namespace FinalProjectFlightManagement.Modules.Airport
{
    public class AirportService : IAirportService
    {
        private readonly Repository.Interface.IGenericRepository<Model.Airport> _repo;

        public AirportService(Repository.Interface.IGenericRepository<Model.Airport> repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<AirportDto>> GetAllAsync()
        {
            var airports = await _repo.GetAllAsync();
            return airports.Select(MapToDto);
        }

        public async Task<AirportDto?> GetByIdAsync(int id)
        {
            var airport = await _repo.GetByIdAsync(id);
            return airport == null ? null : MapToDto(airport);
        }

        public async Task<AirportDto> CreateAsync(CreateAirportDto dto)
        {
            var airport = new Model.Airport
            {
                AirportName = dto.AirportName,
                City        = dto.City,
                IataCode    = dto.IataCode
            };
            return MapToDto(await _repo.AddAsync(airport));
        }

        public async Task<AirportDto?> UpdateAsync(int id, CreateAirportDto dto)
        {
            var airport = await _repo.GetByIdAsync(id);
            if (airport == null) return null;

            airport.AirportName = dto.AirportName;
            airport.City        = dto.City;
            airport.IataCode    = dto.IataCode;
            await _repo.UpdateAsync(airport);
            return MapToDto(airport);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }

        private static AirportDto MapToDto(Model.Airport a)
        {
            return new AirportDto
            {
                AirportId   = a.AirportId,
                AirportName = a.AirportName,
                City        = a.City,
                IataCode    = a.IataCode
            };
        }
    }
}