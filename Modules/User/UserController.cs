using FinalProjectFlightManagement.Modules.User.Dtos;
using FinalProjectFlightManagement.Shared.Helper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProjectFlightManagement.Modules.User
{
    [ApiController]
    [Route("api/user")]
    [Authorize]     
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        private int GetUserId()
        {
            var claim = User.FindFirst("userId")?.Value;
            return int.TryParse(claim, out var id) ? id : 0;
        }

        // GET api/user/profile
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var profile = await _userService.GetProfileAsync(GetUserId());
            if (profile == null)
                return NotFound(ApiResponse<object>.Fail("Profile not found."));

            return Ok(ApiResponse<UserProfileDto>.Ok(profile));
        }

        // PUT api/user/profile
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var updated = await _userService.UpdateProfileAsync(GetUserId(), dto);
            if (updated == null)
                return NotFound(ApiResponse<object>.Fail("User not found."));

            return Ok(ApiResponse<UserProfileDto>.Ok(updated, "Profile updated successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(ApiResponse<IEnumerable<UserProfileDto>>.Ok(users));
        }
    }
}