using FinalProjectFlightManagement.Infrastructure.Data;
using FinalProjectFlightManagement.Modules.Model;
using FinalProjectFlightManagement.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectFlightManagement.Repository.Implementation
{
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        public BookingRepository(FLightContext context): base(context) { }
        public async Task<IEnumerable<Booking>> GetBookingByUserAsync(int userId)
        {
            return await _context.Bookings
                .Include(b => b.Flight).ThenInclude(f => f.Airline)
                .Include(b => b.Flight).ThenInclude(f => f.SourceAirport)
                .Include(b => b.Flight).ThenInclude(f => f.DestinationAirport)
                .Include(b => b.Passengers)
                .Include(b => b.Tickets).ThenInclude(t => t.Seat)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }
        public async Task<Booking> GetBookingWithDetailsAsync(int bookingId) 
        {
            return await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Flight).ThenInclude(f => f.Airline)
                .Include(b => b.Flight).ThenInclude(f => f.SourceAirport)
                .Include(b => b.Flight).ThenInclude(f => f.DestinationAirport)
                .Include(b => b.Passengers)
                .Include(b => b.Tickets).ThenInclude(t => t.Seat)
                 .FirstOrDefaultAsync(b => b.BookingId == bookingId);


        }
        public async Task<bool> CancelBookingAsync(int bookingId) 
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            {
                try
                {
                    var booking = await _context.Bookings
                                .Include(b => b.Tickets).ThenInclude(t => t.Seat)
                                .FirstOrDefaultAsync(b => b.BookingId == bookingId);
                    if (booking == null || booking.Status == BookingStatus.Cancelled) return false;
                    booking.Status = BookingStatus.Cancelled;
                    foreach(var ticket in booking.Tickets)
                    {
                        ticket.Seat.IsAvailable = true;
                    }
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return true;

                }
                catch
                {
                    await transaction.RollbackAsync();
                    return false;
                }
            }
        }
        public async Task<IEnumerable<Booking>> GetAllBookingsWithDetailsAsync()
        {
            return await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Flight).ThenInclude(f => f.Airline)
                .Include(b => b.Flight).ThenInclude(f => f.SourceAirport)
                .Include(b => b.Flight).ThenInclude(f => f.DestinationAirport)
                .Include(b => b.Passengers)
                .Include(b => b.Tickets).ThenInclude(t => t.Seat)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }
    }
}