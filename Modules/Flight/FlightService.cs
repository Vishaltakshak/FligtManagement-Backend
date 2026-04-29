using FinalProjectFlightManagement.Modules.Flight.Dtos;
using FinalProjectFlightManagement.Modules.Model;
using FinalProjectFlightManagement.Modules.Seat.Dtos;
using FinalProjectFlightManagement.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectFlightManagement.Modules.Flight
{
    public class FlightService : IFlightService
    {
    
        private readonly IFlightRepository _flightRepository;

        public FlightService(IFlightRepository flightRepository)
        {
            _flightRepository = flightRepository;
        }
        public async Task<IEnumerable<FlightDto>> GetAllFlightsAsync()
        {
            var flights = await _flightRepository.GetAllAsync();
            return flights.Select(MapToDto);
        }

        public async Task<FlightDto?> GetFlightByIdAsync(int flightId)
        {
            var flight = await _flightRepository.GetFlightWithDetailsAsync(flightId);
            return flight == null ? null : MapToDto(flight);
        }

   
        public async Task<IEnumerable<FlightDto>> SearchFlightsAsync(FlightSearchQueryDto query)
        {
           
            var flights = await _flightRepository.SearchFlightsAsync(
                query.SourceCity, query.DestinationCity, query.date);

            if (query.MaxPrice.HasValue)
            {
               
                flights = flights.Where(f =>
                    f.Seats != null &&
                    f.Seats.Any(s => s.IsAvailable && s.Price <= query.MaxPrice.Value));
            }

            return flights.Select(MapToDto);
        }

        public async Task<IEnumerable<FlightDto>> GetFlightsByStatusAsync(FlightStatus status)
        {
            var flights = await _flightRepository.GetFlightsByStatusAsync(status);
            return flights.Select(MapToDto);
        }

        public async Task<FlightDto> CreateFlightAsync(CreateFlightDto dto)
        {
            int seatSum = dto.EconomySeats + dto.BusinessSeats + dto.FirstClassSeats;
            if (seatSum != dto.TotalSeats)
                throw new InvalidOperationException(
                    $"Economy ({dto.EconomySeats}) + Business ({dto.BusinessSeats}) " +
                    $"+ First ({dto.FirstClassSeats}) = {seatSum} but TotalSeats = {dto.TotalSeats}.");

            if (dto.ArrivalTime <= dto.DepartureTime)
                throw new InvalidOperationException("Arrival time must be after departure time.");

            var flight = new Model.Flight
            {
                FlightName           = dto.FlightName,
                FlightNumber         = dto.FlightNumber,
                AirlineId            = dto.AirlineId,
                SourceAirportId      = dto.SourceAirportId,
                DestinationAirportId = dto.DestinationAirportId,
                DepartureTime        = dto.DepartureTime,
                ArrivalTime          = dto.ArrivalTime,
                TotalSeats           = dto.TotalSeats,
                Status               = FlightStatus.Scheduled
            };

            var created = await _flightRepository.AddAsync(flight);
            int newFlightId = created.FlightId;

            await _flightRepository.GenerateSeatsForFlightAsync(
                newFlightId,
                dto.EconomySeats,   dto.BusinessSeats,   dto.FirstClassSeats,
                dto.EconomyPrice,   dto.BusinessPrice,   dto.FirstClassPrice
            );
            _flightRepository.DetachEntity(created);

            var full = await _flightRepository.GetFlightWithDetailsAsync(newFlightId);
            return MapToDto(full!);
        }

    
        public async Task<FlightDto> UpdateFlightAsync(int flightId, UpdateFlightDto dto)
        {
            var flight = await _flightRepository.GetByIdAsync(flightId);
            if (flight == null)
                throw new KeyNotFoundException($"Flight with ID {flightId} not found.");

            if (dto.ArrivalTime <= dto.DepartureTime)
                throw new InvalidOperationException("Arrival time must be after departure time.");

            flight.FlightName           = dto.FlightName;
            flight.FlightNumber         = dto.FlightNumber;
            flight.SourceAirportId      = dto.SourceAirportId;
            flight.DestinationAirportId = dto.DestinationAirportId;
            flight.DepartureTime        = dto.DepartureTime;
            flight.ArrivalTime          = dto.ArrivalTime;

            await _flightRepository.UpdateAsync(flight);
            var updated = await _flightRepository.GetFlightWithDetailsAsync(flightId);
            return MapToDto(updated!);
        }

 
        public async Task<bool> UpdateFlightStatusAsync(int flightId, UpdateStatusDto dto)
        {
            var flight = await _flightRepository.GetByIdAsync(flightId);
            if (flight == null) return false;

            flight.Status = dto.Status;
            await _flightRepository.UpdateAsync(flight);
            return true;
        }

       
        public async Task<bool> DeleteFlightAsync(int flightId)
        {
            
            return await _flightRepository.DeleteAsync(flightId);
        }

      
        public async Task<IEnumerable<SeatDto>> GetAvailableSeatsAsync(int flightId)
        {
            var seats = await _flightRepository.GetAvailableSeatsAsync(flightId);
            return seats.Select(s => new SeatDto
            {
                SeatId      = s.SeatId,      
                SeatNumber  = s.SeatNumber,
                Class       = s.Class.ToString(),
                Price       = s.Price,        
                IsAvailable = s.IsAvailable,
                FlightId    = s.FlightId
            });
        }

     
        private static FlightDto MapToDto(Model.Flight f)
        {
            var available = f.Seats?.Where(s => s.IsAvailable).ToList() ?? new();

            return new FlightDto
            {
                FlightId      = f.FlightId,
                FlightNumber  = f.FlightNumber ?? string.Empty,
                FlightName    = f.FlightName   ?? string.Empty,
                Status        = f.Status.ToString(),
                DepartureTime = f.DepartureTime,
                ArrivalTime   = f.ArrivalTime,
                Duration      = f.ArrivalTime - f.DepartureTime,

                AirlineId       = f.AirlineId,
                AirlineName     = f.Airline?.AirlineName ?? string.Empty,
                AirlineIataCode = f.Airline?.IataCode    ?? string.Empty,

                SourceAirportId   = f.SourceAirportId,
                SourceAirportName = f.SourceAirport?.AirportName ?? string.Empty,
                SourceCity        = f.SourceAirport?.City        ?? string.Empty,
                SourceIataCode    = f.SourceAirport?.IataCode    ?? string.Empty,

                DestinationAirportId   = f.DestinationAirportId,
                DestinationAirportName = f.DestinationAirport?.AirportName ?? string.Empty,
                DestinationAirportCity = f.DestinationAirport?.City        ?? string.Empty,
                DestinationIataCode    = f.DestinationAirport?.IataCode    ?? string.Empty,

                TotalSeats     = f.TotalSeats,
                AvailableSeats = available.Count,

                EconomyPrice    = f.Seats?.FirstOrDefault(s => s.Class == SeatClass.Economy)?.Price,
                BusinessPrice   = f.Seats?.FirstOrDefault(s => s.Class == SeatClass.Business)?.Price,
                FirstClassPrice = f.Seats?.FirstOrDefault(s => s.Class == SeatClass.First)?.Price
            };
        }
    }
}