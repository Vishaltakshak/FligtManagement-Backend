using System.Security.Claims;
using FinalProjectFlightManagement.Modules.Auth.DTOs;
using FinalProjectFlightManagement.Modules.Auth.Dtos;
using FinalProjectFlightManagement.Repository.Interface;
using FinalProjectFlightManagement.Shared.Helper;

namespace FinalProjectFlightManagement.Modules.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly JwtTokenHelper  _jwtHelper;

        public AuthService(IUserRepository userRepo, JwtTokenHelper jwtHelper)
        {
            _userRepo  = userRepo;
            _jwtHelper = jwtHelper;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto)
        {
            bool emailTaken = await _userRepo.EmailExistAsync(dto.Email);
            if (emailTaken)
                throw new InvalidOperationException("This email is already registered.");

            string refreshToken = _jwtHelper.GenerateRefreshToken();

          
            var user = new Model.User
            {
                UserName               = dto.UserName,
                UserEmail              = dto.Email,
                PasswordHash           = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                UserRole               = dto.Role,
                CreatedAt              = DateTime.UtcNow,
                RefreshToken           = refreshToken,
                RefreshTokenExpiry     = DateTime.UtcNow.AddDays(7)
            };

            await _userRepo.AddAsync(user);

            string accessToken = _jwtHelper.GenerateAccessToken(user);
            return BuildResponse(user, accessToken, refreshToken);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid email or password.");

            string accessToken  = _jwtHelper.GenerateAccessToken(user);
            string refreshToken = _jwtHelper.GenerateRefreshToken();

            user.RefreshToken           = refreshToken;
            user.RefreshTokenExpiry           = DateTime.UtcNow.AddDays(7);
            await _userRepo.UpdateAsync(user);

            return BuildResponse(user, accessToken, refreshToken);
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto)
        {
            ClaimsPrincipal? principal = _jwtHelper.GetPrincipalFromExpiredToken(dto.AccessToken);
            if (principal == null)
                throw new UnauthorizedAccessException("Invalid access token.");

            string? email = principal.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
                throw new UnauthorizedAccessException("Invalid token claims.");

            var user = await _userRepo.GetByEmailAsync(email);

            if (user == null
                || user.RefreshToken       != dto.RefreshToken
                || user.RefreshTokenExpiry < DateTime.UtcNow)
                throw new UnauthorizedAccessException("Refresh token is invalid or has expired.");

            string newAccessToken  = _jwtHelper.GenerateAccessToken(user);
            string newRefreshToken = _jwtHelper.GenerateRefreshToken();

            user.RefreshToken           = newRefreshToken;
            user.RefreshTokenExpiry           = DateTime.UtcNow.AddDays(7);
            await _userRepo.UpdateAsync(user);

            return BuildResponse(user, newAccessToken, newRefreshToken);
        }

        public async Task RevokeTokenAsync(string email)
        {
            var user = await _userRepo.GetByEmailAsync(email);
            if (user == null)
                throw new KeyNotFoundException("User not found.");

            user.RefreshToken           = null;
            user.RefreshTokenExpiry           = null;
            await _userRepo.UpdateAsync(user);
        }

        private static AuthResponseDto BuildResponse(Model.User user, string access, string refresh)
        {
            return new AuthResponseDto
            {
                AccessToken  = access,
                RefreshToken = refresh,
                TokenType    = "Bearer",
                UserId       = user.UserId,
                UserName     = user.UserName,
                Email        = user.UserEmail,
                Role         = user.UserRole.ToString()
            };
        }
    }
}
