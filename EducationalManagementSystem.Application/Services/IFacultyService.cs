using EducationalManagementSystem.Shared.DTOs.Common;
using EducationalManagementSystem.Shared.DTOs.Faculty;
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
        Task<ApiResponse<BulkUploadResponseDto>> BulkUploadFacultyAsync(IFormFile file);
        Task<ApiResponse<List<FacultyBatchDto>>> GetMyBatchesAsync();
        Task<ApiResponse> AssignTradeAsync(int facultyId, AssignTradeDto request);

        Task<ApiResponse<List<FacultyAssignmentDto>>> GetAssignmentsAsync(int facultyId);
        Task<ApiResponse> CreateAssignmentAsync(int facultyId, CreateAssignmentDto request);
        Task<ApiResponse> DeleteAssignmentAsync(int assignmentId, string assignmentType);
        Task<ApiResponse> DeactivateAssignmentAsync(int assignmentId, string assignmentType);
        Task<ApiResponse> ReactivateAssignmentAsync(int assignmentId, string assignmentType);
    }
}
