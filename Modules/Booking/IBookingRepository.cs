using FinalProjectFlightManagement.Modules.Model;

namespace FinalProjectFlightManagement.Repository.Interface
{
    public interface IBookingRepository : IGenericRepository<Booking>
    {
        Task<IEnumerable<Booking>> GetBookingByUserAsync(int userId);
        Task<Booking> GetBookingWithDetailsAsync(int bookingId);
        Task<bool> CancelBookingAsync(int bookingId);
        Task<IEnumerable<Booking>> GetAllBookingsWithDetailsAsync();

    }
}