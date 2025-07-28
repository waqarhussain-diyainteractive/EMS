using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.DTOs.Feedback;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FeedbackController : ControllerBase
    {
        private readonly IStudentFeedbackService _feedbackService;

        public FeedbackController(IStudentFeedbackService feedbackService)
        {
            _feedbackService = feedbackService;
        }

        [HttpPost]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> SubmitFeedback([FromBody] CreateFeedbackDto request)
        {
            var result = await _feedbackService.SubmitFeedbackAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> GetAllFeedback([FromQuery] PaginationFilter filter)
        {
            var result = await _feedbackService.GetAllFeedbackAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> GetFeedbackById(int id)
        {
            var result = await _feedbackService.GetFeedbackByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
