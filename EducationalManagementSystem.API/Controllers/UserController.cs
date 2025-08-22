using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.User;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/staff-users")]
    [ApiController]
    [Authorize]
    public class StaffUsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public StaffUsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Users.View)]
        public async Task<IActionResult> GetAllUsers([FromQuery] PaginationFilter filter)
        {
            var result = await _userService.GetAllUsersAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Permissions.Users.View)]
        public async Task<IActionResult> GetUserById(int id)
        {
            var result = await _userService.GetUserByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Users.Create)]
        public async Task<IActionResult> CreateUser([FromForm] CreateUserDto request)
        {
            var result = await _userService.CreateUserAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.Users.Edit)]
        public async Task<IActionResult> UpdateUser(int id, [FromForm] UpdateUserDto request)
        {
            var result = await _userService.UpdateUserAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = Permissions.Users.Delete)]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("profile/me")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] MyProfileUpdateDto request)
        {
            var result = await _userService.UpdateMyProfileAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("profile/me/picture")]
        public async Task<IActionResult> UploadProfilePicture(IFormFile file)
        {
            var result = await _userService.UploadProfilePictureAsync(file);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("super-admin/profile")]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public async Task<IActionResult> GetMySuperAdminProfile()
        {
            var result = await _userService.GetMySuperAdminProfileAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("super-admin/profile")]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public async Task<IActionResult> UpdateMySuperAdminProfile([FromBody] UpdateSuperAdminProfileDto request)
        {
            var result = await _userService.UpdateMySuperAdminProfileAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("profile/me/change-password")]
        public async Task<IActionResult> ChangeMyPassword([FromBody] ChangePasswordDto request)
        {
            var result = await _userService.ChangeMyPasswordAsync(request);
            return StatusCode(result.StatusCode, result);
        }
    }
}
