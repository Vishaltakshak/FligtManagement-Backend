using FinalProjectFlightManagement.Infrastructure.Data;
using FinalProjectFlightManagement.Modules.User.Dtos;
using FinalProjectFlightManagement.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectFlightManagement.Modules.User
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly FLightContext _context;

        public UserService(IUserRepository userRepo, FLightContext context)
        {
            _repo    = userRepo;
            _context = context;
        }

   
        public async Task<UserProfileDto?> GetProfileAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Bookings)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null) return null;
            return MapToDto(user);
        }
        public async Task<UserProfileDto?> UpdateProfileAsync(int userId, UpdateProfileDto dto)
        {
            var user = await _repo.GetByIdAsync(userId);
            if (user == null) return null;

            if (user.UserEmail != dto.Email)
            {
                bool taken = await _repo.EmailExistAsync(dto.Email);
                if (taken)
                    throw new InvalidOperationException("That email is already in use.");
            }

            user.UserName  = dto.UserName;
            user.UserEmail = dto.Email;
            if (!string.IsNullOrWhiteSpace(dto.Password))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            await _repo.UpdateAsync(user);
            return await GetProfileAsync(userId);
        }
        public async Task<IEnumerable<UserProfileDto>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .Include(u => u.Bookings)
                .ToListAsync();
            return users.Select(MapToDto);
        }

     
        private static UserProfileDto MapToDto(Model.User u)
        {
            return new UserProfileDto
            {
                UserId        = u.UserId,
                UserName      = u.UserName,
                UserEmail     = u.UserEmail,
                Role          = u.UserRole.ToString(),
                CreatedAt     = u.CreatedAt,
                TotalBookings = u.Bookings?.Count ?? 0
            };
        }
    }
}