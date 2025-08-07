using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Application.Utils;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.User;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Security.Claims;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserService(IUserRepository userRepository, IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ApiResponse<UserDto>> CreateUserAsync(CreateUserDto request)
        {
            if (!await _userRepository.IsEmailUniqueAsync(request.Email))
                return new ApiResponse<UserDto> { Success = false, Message = ErrorMessages.EMAIL_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };
            if (!await _userRepository.IsPhoneNumberUniqueAsync(request.PhoneNumber))
                return new ApiResponse<UserDto> { Success = false, Message = ErrorMessages.PHONE_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                PasswordHash = PasswordHasher.Hash(request.Password),
                IsActive = request.IsActive,
                RoleId = request.RoleId
            };

            if (request.ProfilePicture != null)
            {
                user.ProfilePicture = await SaveProfilePictureAsync(request.ProfilePicture);
            }

            var createdUser = await _userRepository.AddAsync(user);
            var userWithRole = await _userRepository.GetUserByIdWithRoleAsync(createdUser.Id);
            return new ApiResponse<UserDto> { Success = true, Data = MapUserToDto(userWithRole!), Message = "User created successfully. Account must be verified to be activated.", StatusCode = (int)HttpStatusCode.Created };
        }

        public async Task<ApiResponse<List<UserDto>>> GetAllUsersAsync(PaginationFilter filter)
        {
            var result = await _userRepository.GetPaginatedUsersAsync(filter);

            var currentUserId = GetCurrentUserId();
            // If the current user is NOT the Super Admin, remove the Super Admin from the list if present.
            if (currentUserId != 1)
            {
                result.Data.RemoveAll(u => u.Id == 1);
            }

            var userDtos = result.Data.Select(MapUserToDto).ToList();
            var totalPages = (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize);
            var paginationInfo = new PaginationInfo
            {
                TotalRecords = result.TotalRecords,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = totalPages,
                HasPreviousPage = filter.PageNumber > 1,
                HasNextPage = filter.PageNumber < totalPages
            };
            return new ApiResponse<List<UserDto>> { Success = true, Data = userDtos, Pagination = paginationInfo, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<UserDto>> GetUserByIdAsync(int id)
        {
            if (id == 1)
            {
                var currentUserId = GetCurrentUserId();
                if (currentUserId == null || currentUserId.Value != 1)
                {
                    return new ApiResponse<UserDto> { Success = false, Message = ErrorMessages.ACCESS_DENIED, StatusCode = (int)HttpStatusCode.Forbidden };
                }
            }

            var user = await _userRepository.GetUserByIdWithRoleAsync(id);
            if (user == null)
                return new ApiResponse<UserDto> { Success = false, Message = ErrorMessages.USER_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            return new ApiResponse<UserDto> { Success = true, Data = MapUserToDto(user), StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<UserDto>> UpdateUserAsync(int id, UpdateUserDto request)
        {
            if (id == 1)
            {
                return new ApiResponse<UserDto> { Success = false, Message = "The Super Admin account cannot be modified through this endpoint.", StatusCode = (int)HttpStatusCode.Forbidden };
            }

            var user = await _userRepository.GetUserByIdWithRoleAsync(id);
            if (user == null)
                return new ApiResponse<UserDto> { Success = false, Message = ErrorMessages.USER_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            if (user.Email != request.Email && !await _userRepository.IsEmailUniqueAsync(request.Email))
                return new ApiResponse<UserDto> { Success = false, Message = ErrorMessages.EMAIL_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };
            if (user.PhoneNumber != request.PhoneNumber && !await _userRepository.IsPhoneNumberUniqueAsync(request.PhoneNumber))
                return new ApiResponse<UserDto> { Success = false, Message = ErrorMessages.PHONE_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };

            user.Name = request.Name;
            user.PhoneNumber = request.PhoneNumber;
            user.Email = request.Email;
            user.IsActive = request.IsActive;
            user.IsEmailVerified = request.IsEmailVerified;
            user.IsPhoneVerified = request.IsPhoneVerified;
            user.RoleId = request.RoleId;

            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                user.PasswordHash = PasswordHasher.Hash(request.Password);
            }
            if (request.ProfilePicture != null)
            {
                user.ProfilePicture = await SaveProfilePictureAsync(request.ProfilePicture);
            }

            await _userRepository.UpdateAsync(user);
            var updatedUser = await _userRepository.GetUserByIdWithRoleAsync(id);
            return new ApiResponse<UserDto> { Success = true, Data = MapUserToDto(updatedUser!), Message = SuccessMessages.UPDATED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> DeleteUserAsync(int id)
        {
            if (id == 1)
            {
                return new ApiResponse { Success = false, Message = ErrorMessages.CANNOT_DELETE_SUPER_ADMIN, StatusCode = (int)HttpStatusCode.BadRequest };
            }

            var user = await _userRepository.GetUserByIdWithRoleAsync(id);
            if (user == null)
                return new ApiResponse { Success = false, Message = ErrorMessages.USER_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            user.IsActive = false;
            await _userRepository.UpdateAsync(user);
            await _userRepository.DeleteAsync(user);

            return new ApiResponse { Success = true, Message = SuccessMessages.DELETED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<UserDto>> UpdateMyProfileAsync(MyProfileUpdateDto request)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return new ApiResponse<UserDto> { Success = false, Message = "Invalid user token.", StatusCode = (int)HttpStatusCode.Unauthorized };

            var user = await _userRepository.GetUserByIdWithRoleAsync(currentUserId.Value);
            if (user == null)
                return new ApiResponse<UserDto> { Success = false, Message = ErrorMessages.USER_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            if (!user.IsActive)
                return new ApiResponse<UserDto> { Success = false, Message = "Your account is deactivated.", StatusCode = (int)HttpStatusCode.Forbidden };

            if (user.PhoneNumber != request.PhoneNumber && !await _userRepository.IsPhoneNumberUniqueAsync(request.PhoneNumber))
                return new ApiResponse<UserDto> { Success = false, Message = ErrorMessages.PHONE_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };

            user.Name = request.Name;
            user.PhoneNumber = request.PhoneNumber;

            await _userRepository.UpdateAsync(user);
            return new ApiResponse<UserDto> { Success = true, Data = MapUserToDto(user), Message = SuccessMessages.PROFILE_UPDATED, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<string>> UploadProfilePictureAsync(IFormFile file)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return new ApiResponse<string> { Success = false, Message = "Invalid user token.", StatusCode = (int)HttpStatusCode.Unauthorized };

            var user = await _userRepository.GetByIdAsync(currentUserId.Value);
            if (user == null)
                return new ApiResponse<string> { Success = false, Message = ErrorMessages.USER_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            if (!user.IsActive)
                return new ApiResponse<string> { Success = false, Message = "Your account is deactivated.", StatusCode = (int)HttpStatusCode.Forbidden };

            var fileUrlPath = await SaveProfilePictureAsync(file);
            user.ProfilePicture = fileUrlPath;
            await _userRepository.UpdateAsync(user);

            return new ApiResponse<string> { Success = true, Data = fileUrlPath, Message = "Profile picture updated successfully.", StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<UserDto>> GetMySuperAdminProfileAsync()
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null || currentUserId.Value != 1)
            {
                return new ApiResponse<UserDto> { Success = false, Message = ErrorMessages.ACCESS_DENIED, StatusCode = (int)HttpStatusCode.Forbidden };
            }

            var user = await _userRepository.GetUserByIdWithRoleAsync(currentUserId.Value);
            if (user == null)
            {
                return new ApiResponse<UserDto> { Success = false, Message = ErrorMessages.USER_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            }

            return new ApiResponse<UserDto> { Success = true, Data = MapUserToDto(user), StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<UserDto>> UpdateMySuperAdminProfileAsync(UpdateSuperAdminProfileDto request)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null || currentUserId.Value != 1)
            {
                return new ApiResponse<UserDto> { Success = false, Message = ErrorMessages.ACCESS_DENIED, StatusCode = (int)HttpStatusCode.Forbidden };
            }

            var user = await _userRepository.GetUserByIdWithRoleAsync(currentUserId.Value);
            if (user == null)
            {
                return new ApiResponse<UserDto> { Success = false, Message = ErrorMessages.USER_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            }

            if (user.PhoneNumber != request.PhoneNumber && !await _userRepository.IsPhoneNumberUniqueAsync(request.PhoneNumber))
            {
                return new ApiResponse<UserDto> { Success = false, Message = ErrorMessages.PHONE_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };
            }

            user.Name = request.Name;
            user.PhoneNumber = request.PhoneNumber;
            user.Email = request.Email;
            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                user.PasswordHash = PasswordHasher.Hash(request.Password);
            }

            await _userRepository.UpdateAsync(user);
            return new ApiResponse<UserDto> { Success = true, Data = MapUserToDto(user), Message = SuccessMessages.PROFILE_UPDATED, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> ChangeMyPasswordAsync(ChangePasswordDto request)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return new ApiResponse { Success = false, Message = "Invalid user token.", StatusCode = (int)HttpStatusCode.Unauthorized };

            var user = await _userRepository.GetByIdAsync(currentUserId.Value);
            if (user == null || user.PasswordHash == null)
                return new ApiResponse { Success = false, Message = ErrorMessages.USER_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            // Verify the old password
            if (!PasswordHasher.Verify(request.OldPassword, user.PasswordHash))
            {
                return new ApiResponse { Success = false, Message = "Incorrect current password.", StatusCode = (int)HttpStatusCode.BadRequest };
            }

            // Hash and set the new password
            user.PasswordHash = PasswordHasher.Hash(request.NewPassword);
            await _userRepository.UpdateAsync(user);

            return new ApiResponse { Success = true, Message = "Password changed successfully.", StatusCode = (int)HttpStatusCode.OK };
        }

        private async Task<string> SaveProfilePictureAsync(IFormFile file)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "profiles");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
            string uniqueFileName = $"{Guid.NewGuid()}_{Path.GetExtension(file.FileName)}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            return $"/images/profiles/{uniqueFileName}";
        }

        private int? GetCurrentUserId()
        {
            var userType = _httpContextAccessor.HttpContext?.User?.FindFirstValue("userType");
            if (userType != "Staff") return null;
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdClaim, out var userId) ? userId : null;
        }

        private UserDto MapUserToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role.Name,
                IsActive = user.IsActive,
                isEmailVerified = user.IsEmailVerified,
                isPhoneVerified = user.IsPhoneVerified,
                ProfilePicture = user.ProfilePicture,
                LastLoginAt = user.LastLoginAt
            };
        }
    }
}
