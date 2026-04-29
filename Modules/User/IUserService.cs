using FinalProjectFlightManagement.Modules.User.Dtos;

namespace FinalProjectFlightManagement.Modules.User
{
    public interface IUserService
    {
        Task<UserProfileDto?> GetProfileAsync(int userId);
        Task<UserProfileDto?> UpdateProfileAsync(int userId, UpdateProfileDto dto);
        Task<IEnumerable<UserProfileDto>> GetAllUsersAsync();
    }
}