using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Shared.Constants;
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
        [Authorize(Policy = Permissions.Students.View)]
        public async Task<IActionResult> GetAllStudents([FromQuery] StudentPaginationFilter filter)
        {
            var result = await _studentService.GetAllStudentsAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Permissions.Students.View)]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var result = await _studentService.GetStudentByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Students.Create)]
        public async Task<IActionResult> CreateStudent([FromForm] CreateStudentDto request)
        {
            var result = await _studentService.CreateStudentAsync(request);
            return StatusCode(result.StatusCode, result);
        }
        
        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.Students.Edit)]
        public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto request)
        {
            var result = await _studentService.UpdateStudentAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}/account")]
        [Authorize(Policy = Permissions.Students.Edit)]
        public async Task<IActionResult> UpdateStudentAccount(int id, [FromBody] UpdateStudentAccountDto request)
        {
            var result = await _studentService.UpdateStudentAccountAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = Permissions.Students.Delete)]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var result = await _studentService.DeleteStudentAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("bulk-upload")]
        [Authorize(Policy = Permissions.Students.BulkUpload)]
        public async Task<IActionResult> BulkUploadStudents(IFormFile file)
        {
            var result = await _studentService.BulkUploadStudentsAsync(file);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("student-template")]
        [Authorize(Policy = Permissions.Students.BulkUpload)]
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
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyEnrollmentsForFeedback()
        {
            var result = await _studentService.GetMyEnrollmentsForFeedbackAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{studentProfileId}/enrollments")]
        [Authorize(Policy = Permissions.Students.ManageEnrollments)]
        public async Task<IActionResult> EnrollStudent(int studentProfileId, [FromBody] EnrollStudentDto request)
        {
            var result = await _studentService.EnrollStudentAsync(studentProfileId, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("enrollments/{enrollmentId}")]
        [Authorize(Policy = Permissions.Students.ManageEnrollments)]
        public async Task<IActionResult> CancelEnrollment(int enrollmentId)
        {
            var result = await _studentService.CancelEnrollmentAsync(enrollmentId);
            return StatusCode(result.StatusCode, result);
        }
    }
}
