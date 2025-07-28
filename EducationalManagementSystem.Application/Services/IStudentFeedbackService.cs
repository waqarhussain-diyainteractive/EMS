using EducationalManagementSystem.Shared.DTOs.Feedback;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.Services
{
    public interface IStudentFeedbackService
    {
        Task<ApiResponse<FeedbackDto>> SubmitFeedbackAsync(CreateFeedbackDto request);
        Task<ApiResponse<List<FeedbackDto>>> GetAllFeedbackAsync(PaginationFilter filter);
        Task<ApiResponse<FeedbackDto>> GetFeedbackByIdAsync(int id);
    }
}
