using EducationalManagementSystem.Shared.DTOs.User;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Http;

namespace EducationalManagementSystem.Application.Services
{
    public interface IUserService
    {
        Task<ApiResponse<List<UserDto>>> GetAllUsersAsync(PaginationFilter filter);
        Task<ApiResponse<UserDto>> GetUserByIdAsync(int id);
        Task<ApiResponse<UserDto>> CreateUserAsync(CreateUserDto request);
        Task<ApiResponse<UserDto>> UpdateUserAsync(int id, UpdateUserDto request);
        Task<ApiResponse> DeleteUserAsync(int id);
        Task<ApiResponse<UserDto>> UpdateMyProfileAsync(MyProfileUpdateDto request);
        Task<ApiResponse<string>> UploadProfilePictureAsync(IFormFile file);
        Task<ApiResponse<UserDto>> GetMySuperAdminProfileAsync();
        Task<ApiResponse<UserDto>> UpdateMySuperAdminProfileAsync(UpdateSuperAdminProfileDto request);
        Task<ApiResponse> ChangeMyPasswordAsync(ChangePasswordDto request);
    }
}
