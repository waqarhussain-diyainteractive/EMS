using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.DTOs.User;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> CreateUser([FromForm] CreateUserDto request)
        {
            var result = await _userService.CreateUserAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> GetAllUsers([FromQuery] UserPaginationFilter filter)
        {
            var result = await _userService.GetAllUsersAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var result = await _userService.GetUserByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> UpdateUser(int id, [FromForm] UpdateUserDto request)
        {
            var result = await _userService.UpdateUserAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        // --- Staff Self-Service Endpoints ---

        [HttpPut("my-profile")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.Faculty)},{nameof(UserRole.HR)}")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] MyProfileUpdateDto request)
        {
            var result = await _userService.UpdateMyProfileAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("my-profile/picture")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.Faculty)},{nameof(UserRole.HR)}")]
        public async Task<IActionResult> UploadProfilePicture(IFormFile file)
        {
            var result = await _userService.UploadProfilePictureAsync(file);
            return StatusCode(result.StatusCode, result);
        }

        // --- Super Admin Self-Service Endpoints ---

        [HttpGet("super-admin/my-profile")]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public async Task<IActionResult> GetMySuperAdminProfile()
        {
            var result = await _userService.GetMySuperAdminProfileAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("super-admin/my-profile")]
        [Authorize(Roles = nameof(UserRole.SuperAdmin))]
        public async Task<IActionResult> UpdateMySuperAdminProfile([FromBody] UpdateSuperAdminProfileDto request)
        {
            var result = await _userService.UpdateMySuperAdminProfileAsync(request);
            return StatusCode(result.StatusCode, result);
        }
    }
}
