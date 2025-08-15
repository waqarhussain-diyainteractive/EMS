using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.DTOs.Student;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public StudentsController(IStudentService studentService, IWebHostEnvironment webHostEnvironment)
        {
            _studentService = studentService;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.HR)}")]
        public async Task<IActionResult> GetAllStudents([FromQuery] StudentPaginationFilter filter)
        {
            var result = await _studentService.GetAllStudentsAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.HR)}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var result = await _studentService.GetStudentByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.HR)}")]
        public async Task<IActionResult> CreateStudent([FromForm] CreateStudentDto request)
        {
            var result = await _studentService.CreateStudentAsync(request);
            return StatusCode(result.StatusCode, result);
        }
        
        [HttpPut("{id}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.HR)}")]
        public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto request)
        {
            var result = await _studentService.UpdateStudentAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}/account")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.HR)}")]
        public async Task<IActionResult> UpdateStudentAccount(int id, [FromBody] UpdateStudentAccountDto request)
        {
            var result = await _studentService.UpdateStudentAccountAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var result = await _studentService.DeleteStudentAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("bulk-upload")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.HR)}")]
        public async Task<IActionResult> BulkUploadStudents(IFormFile file)
        {
            var result = await _studentService.BulkUploadStudentsAsync(file);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("student-template")]
        public IActionResult DownloadStudentTemplate()
        {
            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "templates", "Student_Bulk_Upload_Template.xlsx");

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("Student template file not found.");
            }

            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            var mimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            return File(fileBytes, mimeType, "Student_Bulk_Upload_Template.xlsx");
        }

        [HttpGet("my-enrollments/feedback")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.HR)}, {nameof(UserRole.Student)}")]
        public async Task<IActionResult> GetMyEnrollmentsForFeedback()
        {
            var result = await _studentService.GetMyEnrollmentsForFeedbackAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{studentProfileId}/enrollments")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.HR)}")]
        public async Task<IActionResult> EnrollStudent(int studentProfileId, [FromBody] EnrollStudentDto request)
        {
            var result = await _studentService.EnrollStudentAsync(studentProfileId, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("enrollments/{enrollmentId}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.HR)}")]
        public async Task<IActionResult> CancelEnrollment(int enrollmentId)
        {
            var result = await _studentService.CancelEnrollmentAsync(enrollmentId);
            return StatusCode(result.StatusCode, result);
        }
    }
}
