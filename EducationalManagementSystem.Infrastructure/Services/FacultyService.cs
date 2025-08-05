using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Application.Utils;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Faculty;
using EducationalManagementSystem.Shared.DTOs.User;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Text.RegularExpressions;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class FacultyService : IFacultyService
    {
        private readonly IUserRepository _userRepository;
        private readonly IFacultyRepository _facultyRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FacultyService(
            IUserRepository userRepository,
            IFacultyRepository facultyRepository,
            IWebHostEnvironment webHostEnvironment,
            IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _facultyRepository = facultyRepository;
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ApiResponse<FacultyDto>> CreateFacultyAsync(CreateFacultyDto request)
        {
            // Auto-generate credentials if not provided
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                var sanitizedName = Regex.Replace(request.Name.ToLower(), @"\s+", ".");
                request.Email = $"{sanitizedName}@mailinator.com";
            }
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                var sanitizedName = Regex.Replace(request.Name.ToLower(), @"\s+", ".");
                request.Password = $"{sanitizedName}@123";
            }

            if (!await _userRepository.IsEmailUniqueAsync(request.Email))
                return new ApiResponse<FacultyDto> { Success = false, Message = ErrorMessages.EMAIL_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };
            if (!await _userRepository.IsPhoneNumberUniqueAsync(request.PhoneNumber))
                return new ApiResponse<FacultyDto> { Success = false, Message = ErrorMessages.PHONE_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };
            if (!await _facultyRepository.IsEmployeeIdUniqueAsync(request.EmployeeId))
                return new ApiResponse<FacultyDto> { Success = false, Message = "Employee ID already exists.", StatusCode = (int)HttpStatusCode.BadRequest };
            if (!await _facultyRepository.IsCNICUniqueAsync(request.CNIC))
                return new ApiResponse<FacultyDto> { Success = false, Message = "A faculty member with this CNIC already exists.", StatusCode = (int)HttpStatusCode.BadRequest };

            if (!string.IsNullOrEmpty(request.ReferenceEmployeeId))
            {
                var referrerExists = await _facultyRepository.ExistsAsync(f => f.EmployeeId == request.ReferenceEmployeeId);
                if (!referrerExists)
                {
                    return new ApiResponse<FacultyDto> { Success = false, Message = "The provided Reference Employee ID does not exist.", StatusCode = (int)HttpStatusCode.BadRequest };
                }
            }

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                PasswordHash = PasswordHasher.Hash(request.Password),
                IsActive = false,
                RoleId = (int)UserRole.Faculty
            };
            if (request.ProfilePicture != null)
            {
                user.ProfilePicture = await SaveProfilePictureAsync(request.ProfilePicture);
            }
            var createdUser = await _userRepository.AddAsync(user);

            var facultyProfile = new Faculty
            {
                UserId = createdUser.Id,
                EmployeeId = request.EmployeeId,
                CNIC = request.CNIC,
                DateOfBirth = request.DateOfBirth ?? DateTime.UtcNow.AddYears(-25),
                Gender = request.Gender,
                Qualification = request.Qualification ?? "Not Provided",
                Experience = request.Experience ?? "Not Provided",
                MaritalStatus = request.MaritalStatus,
                ReferenceEmployeeId = request.ReferenceEmployeeId,
                JoiningDate = request.JoiningDate ?? DateTime.UtcNow,
                Salary = request.Salary ?? 0,
                Status = FacultyStatus.Active
            };
            await _facultyRepository.AddAsync(facultyProfile);

            var fullFaculty = await _facultyRepository.GetFacultyByIdWithUserAsync(facultyProfile.Id);
            return new ApiResponse<FacultyDto> { Success = true, Data = MapFacultyToDto(fullFaculty!), Message = "Faculty created successfully. Account must be verified to be activated.", StatusCode = (int)HttpStatusCode.Created };
        }

        public async Task<ApiResponse<List<FacultyDto>>> GetAllFacultyAsync(PaginationFilter filter)
        {
            var result = await _facultyRepository.GetPaginatedFacultyAsync(filter);
            var facultyDtos = result.Data.Select(MapFacultyToDto).ToList();
            var paginationInfo = new PaginationInfo
            {
                TotalRecords = result.TotalRecords,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize),
                HasPreviousPage = filter.PageNumber > 1,
                HasNextPage = filter.PageNumber < (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize)
            };
            return new ApiResponse<List<FacultyDto>> { Success = true, Data = facultyDtos, Pagination = paginationInfo, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<FacultyDto>> GetFacultyByIdAsync(int id)
        {
            var faculty = await _facultyRepository.GetFacultyByIdWithUserAsync(id);
            if (faculty == null)
            {
                return new ApiResponse<FacultyDto> { Success = false, Message = ErrorMessages.FACULTY_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            }
            return new ApiResponse<FacultyDto> { Success = true, Data = MapFacultyToDto(faculty), StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<FacultyDto>> UpdateFacultyAsync(int id, UpdateFacultyDto request)
        {
            var faculty = await _facultyRepository.GetFacultyByIdWithUserAsync(id);
            if (faculty == null)
            {
                return new ApiResponse<FacultyDto> { Success = false, Message = ErrorMessages.FACULTY_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            }

            if (faculty.User.PhoneNumber != request.PhoneNumber && !await _userRepository.IsPhoneNumberUniqueAsync(request.PhoneNumber))
                return new ApiResponse<FacultyDto> { Success = false, Message = ErrorMessages.PHONE_ALREADY_EXISTS, StatusCode = (int)HttpStatusCode.BadRequest };
            if (faculty.EmployeeId != request.EmployeeId && !await _facultyRepository.IsEmployeeIdUniqueAsync(request.EmployeeId))
                return new ApiResponse<FacultyDto> { Success = false, Message = "Employee ID already exists.", StatusCode = (int)HttpStatusCode.BadRequest };
            if (faculty.CNIC != request.CNIC && !await _facultyRepository.IsCNICUniqueAsync(request.CNIC))
                return new ApiResponse<FacultyDto> { Success = false, Message = "A faculty member with this CNIC already exists.", StatusCode = (int)HttpStatusCode.BadRequest };

            if (request.ProfilePicture != null)
            {
                faculty.User.ProfilePicture = await SaveProfilePictureAsync(request.ProfilePicture);
            }

            if (!string.IsNullOrEmpty(request.ReferenceEmployeeId))
            {
                var referrerExists = await _facultyRepository.ExistsAsync(f => f.EmployeeId == request.ReferenceEmployeeId);
                if (!referrerExists)
                {
                    return new ApiResponse<FacultyDto> { Success = false, Message = "The provided Reference Employee ID does not exist.", StatusCode = (int)HttpStatusCode.BadRequest };
                }
            }

            faculty.User.Name = request.Name;
            faculty.User.PhoneNumber = request.PhoneNumber;
            faculty.EmployeeId = request.EmployeeId;
            faculty.CNIC = request.CNIC;
            faculty.DateOfBirth = request.DateOfBirth;
            faculty.Gender = request.Gender;
            faculty.Qualification = request.Qualification;
            faculty.Experience = request.Experience;
            faculty.MaritalStatus = request.MaritalStatus;
            faculty.ReferenceEmployeeId = request.ReferenceEmployeeId;
            faculty.Salary = request.Salary;
            faculty.Status = request.Status;

            if (faculty.Status == FacultyStatus.Active)
                faculty.User.IsActive = true;

            if (faculty.Status != FacultyStatus.Active)
                faculty.User.IsActive = false;

            await _facultyRepository.UpdateAsync(faculty);
            return new ApiResponse<FacultyDto> { Success = true, Data = MapFacultyToDto(faculty), Message = SuccessMessages.UPDATED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> DeleteFacultyAsync(int id)
        {
            var faculty = await _facultyRepository.GetFacultyByIdWithUserAsync(id);
            if (faculty == null)
            {
                return new ApiResponse { Success = false, Message = ErrorMessages.FACULTY_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            }

            await _userRepository.DeleteAsync(faculty.User);
            return new ApiResponse { Success = true, Message = SuccessMessages.DELETED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        private async Task<string> SaveProfilePictureAsync(IFormFile file)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "profiles");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
            string uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
            return $"/images/profiles/{uniqueFileName}";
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
                ProfilePicture = user.ProfilePicture,
                LastLoginAt = user.LastLoginAt
            };
        }

        private FacultyDto MapFacultyToDto(Faculty faculty)
        {
            return new FacultyDto
            {
                Id = faculty.Id,
                EmployeeId = faculty.EmployeeId,
                CNIC = faculty.CNIC,
                DateOfBirth = faculty.DateOfBirth,
                Gender = faculty.Gender,
                Qualification = faculty.Qualification,
                Experience = faculty.Experience,
                MaritalStatus = faculty.MaritalStatus,
                ReferenceEmployeeId = faculty.ReferenceEmployeeId,
                JoiningDate = faculty.JoiningDate,
                Salary = faculty.Salary,
                Status = faculty.Status,
                User = MapUserToDto(faculty.User)
            };
        }
    }
}