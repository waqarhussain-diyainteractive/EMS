using EducationalManagementSystem.Shared.DTOs.Faculty;
using EducationalManagementSystem.Shared.DTOs.User;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Http;

namespace EducationalManagementSystem.Application.Services
{
    public interface IFacultyService
    {
        Task<ApiResponse<FacultyDto>> CreateFacultyAsync(CreateFacultyDto request);
        Task<ApiResponse<List<FacultyDto>>> GetAllFacultyAsync(PaginationFilter filter);
        Task<ApiResponse<FacultyDto>> GetFacultyByIdAsync(int id);
        Task<ApiResponse<FacultyDto>> UpdateFacultyAsync(int id, UpdateFacultyDto request);
        Task<ApiResponse> DeleteFacultyAsync(int id);
        Task<ApiResponse<string>> UploadFacultyProfilePictureAsync(int facultyId, IFormFile file);
    }
}
