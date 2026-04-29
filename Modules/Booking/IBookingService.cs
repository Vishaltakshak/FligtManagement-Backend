using FinalProjectFlightManagement.Modules.Booking.Dtos;

namespace FinalProjectFlightManagement.Modules.Booking
{
    public interface IBookingService
    {
        Task<BookingResponseDto> CreateBookingAsync(int userId, CreateBookingDto dto);
        Task<bool> CancelBookingAsync(int bookingId, int userId, bool isAdmin = false);
        Task<IEnumerable<BookingResponseDto>> GetUserBookingsAsync(int userId);
        Task<BookingResponseDto?> GetBookingByIdAsync(int bookingId, int userId, bool isAdmin = false);
        Task<IEnumerable<BookingResponseDto>> GetAllBookingsAsync();
    }
}