using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Enums;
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

        // --- Admin Endpoints ---

        // GET api/staff-users
        [HttpGet]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> GetAllUsers([FromQuery] PaginationFilter filter)
        {
            var result = await _userService.GetAllUsersAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        // GET api/staff-users/2
        [HttpGet("{id}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var result = await _userService.GetUserByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        // POST api/staff-users
        [HttpPost]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> CreateUser([FromForm] CreateUserDto request)
        {
            var result = await _userService.CreateUserAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        // PUT api/staff-users/2
        [HttpPut("{id}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> UpdateUser(int id, [FromForm] UpdateUserDto request)
        {
            var result = await _userService.UpdateUserAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        // DELETE api/staff-users/2
        [HttpDelete("{id}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        // --- Staff Self-Service Endpoints ---

        // PUT api/staff-users/profile/me
        [HttpPut("profile/me")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.Faculty)},{nameof(UserRole.HR)}")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] MyProfileUpdateDto request)
        {
            var result = await _userService.UpdateMyProfileAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        // POST api/staff-users/profile/me/picture
        [HttpPost("profile/me/picture")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.Faculty)},{nameof(UserRole.HR)}")]
        public async Task<IActionResult> UploadProfilePicture(IFormFile file)
        {
            var result = await _userService.UploadProfilePictureAsync(file);
            return StatusCode(result.StatusCode, result);
        }

        // --- Super Admin Self-Service Endpoints ---

        // GET api/staff-users/super-admin/profile
        [HttpGet("super-admin/profile")]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public async Task<IActionResult> GetMySuperAdminProfile()
        {
            var result = await _userService.GetMySuperAdminProfileAsync();
            return StatusCode(result.StatusCode, result);
        }

        // PUT api/staff-users/super-admin/profile
        [HttpPut("super-admin/profile")]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public async Task<IActionResult> UpdateMySuperAdminProfile([FromBody] UpdateSuperAdminProfileDto request)
        {
            var result = await _userService.UpdateMySuperAdminProfileAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("profile/me/change-password")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.Faculty)},{nameof(UserRole.HR)}")]
        public async Task<IActionResult> ChangeMyPassword([FromBody] ChangePasswordDto request)
        {
            var result = await _userService.ChangeMyPasswordAsync(request);
            return StatusCode(result.StatusCode, result);
        }
    }
}
