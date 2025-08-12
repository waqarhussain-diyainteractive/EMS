using EducationalManagementSystem.Shared.DTOs.Common;
using EducationalManagementSystem.Shared.DTOs.Student;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Http;

namespace EducationalManagementSystem.Application.Services
{
    public interface IStudentService
    {
        Task<ApiResponse<StudentDto>> CreateStudentAsync(CreateStudentDto request);
        Task<ApiResponse<List<StudentDto>>> GetAllStudentsAsync(StudentPaginationFilter filter);
        Task<ApiResponse<StudentDto>> GetStudentByIdAsync(int id);
        Task<ApiResponse<StudentDto>> UpdateStudentAsync(int id, UpdateStudentDto request);
        Task<ApiResponse> DeleteStudentAsync(int id);
        Task<ApiResponse<BulkUploadResponseDto>> BulkUploadStudentsAsync(IFormFile file);
        Task<ApiResponse<StudentDto>> UpdateStudentAccountAsync(int studentProfileId, UpdateStudentAccountDto request);
        Task<ApiResponse<List<StudentEnrollmentListDto>>> GetMyEnrollmentsForFeedbackAsync();
        Task<ApiResponse<StudentTradeDto>> EnrollStudentAsync(int studentProfileId, EnrollStudentDto request);
        Task<ApiResponse> CancelEnrollmentAsync(int enrollmentId);
    }
}
