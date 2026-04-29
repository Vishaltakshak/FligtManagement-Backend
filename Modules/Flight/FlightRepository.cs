using FinalProjectFlightManagement.Infrastructure.Data;
using FinalProjectFlightManagement.Modules.Model;
using FinalProjectFlightManagement.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectFlightManagement.Repository.Implementation
{
    public class FlightRepository: GenericRepository<Flight>, IFlightRepository
    {

        public FlightRepository(FLightContext context) : base(context)
        {
        }

        public void DetachEntity(Flight entity)
        {
            _context.Entry(entity).State = EntityState.Detached;
        }

      
        public new async Task<IEnumerable<Flight>> GetAllAsync()
        {
            return await _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.SourceAirport)
                .Include(f => f.DestinationAirport)
                .Include(f => f.Seats)
                .ToListAsync();
        }
        public async Task<IEnumerable<Flight>> SearchFlightsAsync (string sourceCity, string destCity, DateTime date)
        {
            return await _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.SourceAirport)
                .Include(f => f.DestinationAirport)
                .Include(f => f.Seats)
                .Where(f => f.SourceAirport.City.ToLower() == sourceCity.ToLower() &&
                 f.DestinationAirport.City.ToLower() == destCity.ToLower() &&
                 f.DepartureTime.Date == date.Date &&
                 f.Status == FlightStatus.Scheduled
                ).ToListAsync();
        }
        public async Task<IEnumerable<Flight>> GetFlightsByStatusAsync(FlightStatus status) 
        {
            return await _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.SourceAirport)
                .Include(f => f.DestinationAirport)
                .Include(f => f.Seats)
                .Where(f => f.Status == status)
                .ToListAsync();
        }
        public async Task<Flight> GetFlightWithDetailsAsync(int flightId)
        {
            return await _context.Flights
                .Include(f =>f.Airline)
                .Include(f => f.SourceAirport)
                .Include(f => f.DestinationAirport)
                .Include(f => f.Seats)
                .Include(f => f.Bookings)
                    .ThenInclude(b => b.Passengers)
                .FirstOrDefaultAsync(f => f.FlightId == flightId);
        }
        public async Task<IEnumerable<Seat>> GetAvailableSeatsAsync(int flightId)
        {
            return await _context.Seats
                .FromSqlInterpolated($"EXEC sp_GetAvailableSeats @FlightId = {flightId}")
                .ToListAsync();
        }
        public async Task GenerateSeatsForFlightAsync(
                int flightId,
                int economySeats, int businessSeats, int firstClassSeats,
                decimal economyPrice, decimal businessPrice, decimal firstClassPrice)
            {
                var seats = new List<Seat>();
                var cols = new[] { "A", "B", "C", "D", "E", "F" };
                int currentRow = 1;
            
                int generated = 0;
                int firstRows = (int)Math.Ceiling(firstClassSeats / 6.0);
                for (int row = currentRow; row < currentRow + firstRows && generated < firstClassSeats; row++)
                    foreach (var col in cols)
                    {
                        if (generated >= firstClassSeats) break;
                        seats.Add(new Seat
                        {
                            FlightId = flightId,
                            SeatNumber = $"{row}{col}",
                            Class = SeatClass.First,
                            Price = firstClassPrice
                        });
                        generated++;
                    }
                currentRow += firstRows;
            
             
                generated = 0;
                int businessRows = (int)Math.Ceiling(businessSeats / 6.0);
                for (int row = currentRow; row < currentRow + businessRows && generated < businessSeats; row++)
                    foreach (var col in cols)
                    {
                        if (generated >= businessSeats) break;
                        seats.Add(new Seat
                        {
                            FlightId = flightId,
                            SeatNumber = $"{row}{col}",
                            Class = SeatClass.Business,
                            Price = businessPrice
                        });
                        generated++;
                    }
                currentRow += businessRows;
                generated = 0;
                int economyRows = (int)Math.Ceiling(economySeats / 6.0);
                for (int row = currentRow; row < currentRow + economyRows && generated < economySeats; row++)
                    foreach (var col in cols)
                    {
                        if (generated >= economySeats) break;
                        seats.Add(new Seat
                        {
                            FlightId = flightId,
                            SeatNumber = $"{row}{col}",
                            Class = SeatClass.Economy,
                            Price = economyPrice
                        });
                        generated++;
                    }
            
                await _context.Seats.AddRangeAsync(seats);
                await _context.SaveChangesAsync();

              
                foreach (var seat in seats)
                    _context.Entry(seat).State = EntityState.Detached;
            }

    }
}