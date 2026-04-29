using FinalProjectFlightManagement.Modules.Auth.Dtos;
using FinalProjectFlightManagement.Modules.Auth.DTOs;

namespace FinalProjectFlightManagement.Modules.Auth{
    public interface IAuthService{
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
        Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto);
        Task RevokeTokenAsync(string email);
     }
}