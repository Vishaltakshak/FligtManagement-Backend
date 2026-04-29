using FinalProjectFlightManagement.Infrastructure.Data;
using FinalProjectFlightManagement.Modules.Booking.Dtos;
using FinalProjectFlightManagement.Modules.Model;
using FinalProjectFlightManagement.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectFlightManagement.Modules.Booking
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly FLightContext _context;

        public BookingService(IBookingRepository bookingRepo, FLightContext context)
        {
            _bookingRepo = bookingRepo;
            _context     = context; 
        }

    
        public async Task<BookingResponseDto> CreateBookingAsync(int userId, CreateBookingDto dto)
        {
            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
               
                var flight = await _context.Flights
                    .Include(f => f.Airline)
                    .Include(f => f.SourceAirport)
                    .Include(f => f.DestinationAirport)
                    .FirstOrDefaultAsync(f => f.FlightId == dto.FlightId);

                if (flight == null)
                    throw new KeyNotFoundException("Flight not found.");

                if (flight.Status != FlightStatus.Scheduled)
                    throw new InvalidOperationException(
                        $"Flight {flight.FlightNumber} is not available for booking (Status: {flight.Status}).");

              
                var requestedSeatIds = dto.Passengers.Select(p => p.SeatId).ToList();

           
                if (requestedSeatIds.Distinct().Count() != requestedSeatIds.Count)
                    throw new InvalidOperationException("Duplicate seat selection in request.");

                var seats = await _context.Seats
                    .Where(s => requestedSeatIds.Contains(s.SeatId) && s.FlightId == dto.FlightId)
                    .ToListAsync();

                if (seats.Count != requestedSeatIds.Count)
                    throw new InvalidOperationException(
                        "One or more selected seats do not belong to this flight.");

                var takenSeats = seats.Where(s => !s.IsAvailable).Select(s => s.SeatNumber).ToList();
                if (takenSeats.Any())
                    throw new InvalidOperationException(
                        $"Seat(s) {string.Join(", ", takenSeats)} are no longer available.");

                decimal totalFare = seats.Sum(s => s.Price);

                var booking = new Model.Booking
                {
                    UserId      = userId,
                    FlightId    = dto.FlightId,
                    BookingDate = DateTime.UtcNow,
                    CreatedAt   = DateTime.UtcNow,
                    Status      = BookingStatus.Confirmed,
                    TotalFare   = totalFare
                };

                await _context.Bookings.AddAsync(booking);
                await _context.SaveChangesAsync(); 
                foreach (var passengerDto in dto.Passengers)
                {
                    var seat = seats.First(s => s.SeatId == passengerDto.SeatId);

                    var passenger = new Passenger
                    {
                        FirstName = passengerDto.FirstName,
                        LastName  = passengerDto.LastName,
                        Age       = passengerDto.Age,
                        Type      = passengerDto.Type,
                        Gender    = passengerDto.Gender,
                        BookingId = booking.BookingId
                    };

                    await _context.Passengers.AddAsync(passenger);
                    await _context.SaveChangesAsync(); 

                    var ticket = new Ticket
                    {
                        BookingId    = booking.BookingId,
                        PassengerId  = passenger.PassengerId,
                        SeatId       = seat.SeatId,
                        TicketNumber = GenerateTicketNumber(flight.FlightNumber, seat.SeatNumber),
                        Fare         = seat.Price
                    };

                    await _context.Tickets.AddAsync(ticket);
                    seat.IsAvailable = false;
                }

                await _context.SaveChangesAsync();
                await tx.CommitAsync();
                var fullBooking = await _bookingRepo.GetBookingWithDetailsAsync(booking.BookingId);
                return MapToDto(fullBooking!);
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

    
        public async Task<bool> CancelBookingAsync(int bookingId, int userId, bool isAdmin = false)
        {
            if (!isAdmin)
            {
                var booking = await _bookingRepo.GetByIdAsync(bookingId);
                if (booking == null) return false;
                if (booking.UserId != userId)
                    throw new UnauthorizedAccessException(
                        "You are not authorised to cancel this booking.");
            }
            return await _bookingRepo.CancelBookingAsync(bookingId);
        }

 
        public async Task<IEnumerable<BookingResponseDto>> GetUserBookingsAsync(int userId)
        {
            var bookings = await _bookingRepo.GetBookingByUserAsync(userId);
            return bookings.Select(MapToDto);
        }


        public async Task<BookingResponseDto?> GetBookingByIdAsync(
            int bookingId, int userId, bool isAdmin = false)
        {
            var booking = await _bookingRepo.GetBookingWithDetailsAsync(bookingId);
            if (booking == null) return null;

            if (!isAdmin && booking.UserId != userId)
                throw new UnauthorizedAccessException(
                    "You are not authorised to view this booking.");

            return MapToDto(booking);
        }

        public async Task<IEnumerable<BookingResponseDto>> GetAllBookingsAsync()
        {
            var bookings = await _bookingRepo.GetAllBookingsWithDetailsAsync();
            return bookings.Select(MapToDto);
        }

        private static string GenerateTicketNumber(string flightNumber, string seatNumber)
        {
            string datePart = DateTime.UtcNow.ToString("yyyyMMdd");
            string uid = Guid.NewGuid().ToString()[..4].ToUpper();
            return $"TKT-{flightNumber}-{seatNumber}-{datePart}-{uid}";
        }

        private static BookingResponseDto MapToDto(Model.Booking b) => new()
        {
            BookingId       = b.BookingId,
            Status          = b.Status.ToString(),
            BookingDate     = b.BookingDate,
            TotalFare       = b.TotalFare,
            UserId          = b.UserId,
            UserName        = b.User?.UserName        ?? string.Empty,
            FlightId        = b.FlightId,
            FlightNumber    = b.Flight?.FlightNumber  ?? string.Empty,
            SourceCity      = b.Flight?.SourceAirport?.City      ?? string.Empty,
            DestinationCity = b.Flight?.DestinationAirport?.City ?? string.Empty,
            DepartureTime   = b.Flight?.DepartureTime ?? default,
            ArrivalTime     = b.Flight?.ArrivalTime   ?? default,
            AirlineName     = b.Flight?.Airline?.AirlineName ?? string.Empty,
            Tickets         = b.Tickets?.Select(t => new TicketDto
            {
                TicketId          = t.TicketId,
                TicketNumber      = t.TicketNumber,
                Fare              = t.Fare,
                PassengerId       = t.PassengerId,
                PassengerFullName = t.Passenger != null
                                    ? $"{t.Passenger.FirstName} {t.Passenger.LastName}"
                                    : string.Empty,
                SeatId    = t.SeatId,
                SeatNumber = t.Seat?.SeatNumber   ?? string.Empty,
                SeatClass  = t.Seat?.Class.ToString() ?? string.Empty
            }).ToList() ?? new List<TicketDto>()
        };
    }
}