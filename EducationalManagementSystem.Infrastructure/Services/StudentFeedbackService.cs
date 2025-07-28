using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Feedback;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Security.Claims;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class StudentFeedbackService : IStudentFeedbackService
    {
        private readonly IStudentFeedbackRepository _feedbackRepository;
        private readonly IStudentProfileRepository _studentProfileRepository;
        private readonly IStudentTradeRepository _studentTradeRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public StudentFeedbackService(
            IStudentFeedbackRepository feedbackRepository,
            IStudentProfileRepository studentProfileRepository,
            IStudentTradeRepository studentTradeRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _feedbackRepository = feedbackRepository;
            _studentProfileRepository = studentProfileRepository;
            _studentTradeRepository = studentTradeRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ApiResponse<FeedbackDto>> SubmitFeedbackAsync(CreateFeedbackDto request)
        {
            var (currentUserId, userType) = GetCurrentUserDetails();
            if (currentUserId == null || userType != "Student")
            {
                return new ApiResponse<FeedbackDto> { Success = false, Message = "Only students can submit feedback.", StatusCode = (int)HttpStatusCode.Unauthorized };
            }

            var studentProfile = (await _studentProfileRepository.FindAsync(p => p.StudentUserId == currentUserId.Value)).FirstOrDefault();
            if (studentProfile == null)
            {
                return new ApiResponse<FeedbackDto> { Success = false, Message = ErrorMessages.STUDENT_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            }

            // --- THIS IS THE FIX ---
            // Use the new repository method to get the enrollment with all its details loaded.
            var enrollment = await _studentTradeRepository.GetEnrollmentByIdWithDetailsAsync(request.StudentTradeId);
            if (enrollment == null || enrollment.StudentProfileId != studentProfile.Id)
            {
                return new ApiResponse<FeedbackDto> { Success = false, Message = "You are not enrolled in the specified trade.", StatusCode = (int)HttpStatusCode.Forbidden };
            }
            // --- END OF FIX ---

            if (await _feedbackRepository.HasSubmittedFeedbackForEnrollmentAsync(request.StudentTradeId))
            {
                return new ApiResponse<FeedbackDto> { Success = false, Message = "You have already submitted feedback for this enrollment.", StatusCode = (int)HttpStatusCode.BadRequest };
            }

            var feedback = new StudentFeedback
            {
                // Now that we are using the corrected StudentFeedback entity, we only need to link the enrollment ID.
                StudentTradeId = request.StudentTradeId,
                TrainingQualityRating = request.TrainingQualityRating,
                FacilityRating = request.FacilityRating,
                InstructorRating = request.InstructorRating,
                OverallRating = request.OverallRating,
                Comments = request.Comments,
                Suggestions = request.Suggestions,
                FeedbackDate = DateTime.UtcNow
            };

            var createdFeedback = await _feedbackRepository.AddAsync(feedback);
            var detailedFeedback = await _feedbackRepository.GetByIdWithDetailsAsync(createdFeedback.Id);

            return new ApiResponse<FeedbackDto> { Success = true, Data = MapFeedbackToDto(detailedFeedback!), Message = "Feedback submitted successfully.", StatusCode = (int)HttpStatusCode.Created };
        }

        public async Task<ApiResponse<List<FeedbackDto>>> GetAllFeedbackAsync(PaginationFilter filter)
        {
            var feedbackList = await _feedbackRepository.GetAllWithDetailsAsync();
            var feedbackDtos = feedbackList.Select(MapFeedbackToDto).ToList();
            // Add pagination logic here
            return new ApiResponse<List<FeedbackDto>> { Success = true, Data = feedbackDtos, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<FeedbackDto>> GetFeedbackByIdAsync(int id)
        {
            var feedback = await _feedbackRepository.GetByIdWithDetailsAsync(id);
            if (feedback == null)
            {
                return new ApiResponse<FeedbackDto> { Success = false, Message = "Feedback not found.", StatusCode = (int)HttpStatusCode.NotFound };
            }
            return new ApiResponse<FeedbackDto> { Success = true, Data = MapFeedbackToDto(feedback), StatusCode = (int)HttpStatusCode.OK };
        }

        private (int?, string?) GetCurrentUserDetails()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var userTypeClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue("userType");
            var userId = int.TryParse(userIdClaim, out var id) ? (int?)id : null;
            return (userId, userTypeClaim);
        }

        private FeedbackDto MapFeedbackToDto(StudentFeedback feedback)
        {
            return new FeedbackDto
            {
                Id = feedback.Id,
                StudentName = feedback.StudentTrade.StudentProfile.Name,
                TradeName = feedback.StudentTrade.TradeBatch.ExaminationBoardTrade.Trade.Name,
                BoardName = feedback.StudentTrade.TradeBatch.ExaminationBoardTrade.ExaminationBoard.Name,
                BatchNumber = feedback.StudentTrade.TradeBatch.BatchNumber,
                Session = feedback.StudentTrade.TradeBatch.Session,
                FeedbackDate = feedback.FeedbackDate,
                TrainingQualityRating = feedback.TrainingQualityRating,
                FacilityRating = feedback.FacilityRating,
                InstructorRating = feedback.InstructorRating,
                OverallRating = feedback.OverallRating,
                Comments = feedback.Comments,
                Suggestions = feedback.Suggestions
            };
        }
    }
}
