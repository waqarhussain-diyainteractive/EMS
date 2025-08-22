using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Faculty;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FacultyController : ControllerBase
    {
        private readonly IFacultyService _facultyService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public FacultyController(IFacultyService facultyService, IWebHostEnvironment webHostEnvironment)
        {
            _facultyService = facultyService;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Faculty.View)]
        public async Task<IActionResult> GetAllFaculty([FromQuery] PaginationFilter filter)
        {
            var result = await _facultyService.GetAllFacultyAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Permissions.Faculty.View)]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> GetFacultyById(int id)
        {
            var result = await _facultyService.GetFacultyByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Faculty.Create)]
        public async Task<IActionResult> CreateFaculty([FromForm] CreateFacultyDto request)
        {
            var result = await _facultyService.CreateFacultyAsync(request);
            return StatusCode(result.StatusCode, result);
        }
        
        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.Faculty.Edit)]
        public async Task<IActionResult> UpdateFaculty(int id, [FromForm] UpdateFacultyDto request)
        {
            var result = await _facultyService.UpdateFacultyAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = Permissions.Faculty.Delete)]
        public async Task<IActionResult> DeleteFaculty(int id)
        {
            var result = await _facultyService.DeleteFacultyAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("bulk-upload")]
        [Authorize(Policy = Permissions.Faculty.Create)]
        public async Task<IActionResult> BulkUploadFaculty(IFormFile file)
        {
            var result = await _facultyService.BulkUploadFacultyAsync(file);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("template")]
        [Authorize(Policy = Permissions.Faculty.Create)]
        public IActionResult DownloadTemplate()
        {
            // 5. Construct the full path to the file within wwwroot
            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "templates", "Faculty_Bulk_Upload_Template.xlsx");

            // 6. Check if the file exists
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("Template file not found.");
            }

            // 7. Read the file into a byte array and return it
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            var mimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            return File(fileBytes, mimeType, "Faculty_Bulk_Upload_Template.xlsx");
        }

        [HttpGet("my-batches")]
        [Authorize(Roles = nameof(UserRole.Faculty))]
        public async Task<IActionResult> GetMyBatches()
        {
            var result = await _facultyService.GetMyBatchesAsync();
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{facultyId}/trades")]
        [Authorize(Policy = Permissions.Faculty.ManageAssignments)]
        public async Task<IActionResult> AssignTrade(int facultyId, [FromBody] AssignTradeDto request)
        {
            var result = await _facultyService.AssignTradeAsync(facultyId, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{facultyId}/assignments")]
        [Authorize(Policy = Permissions.Faculty.ManageAssignments)]
        public async Task<IActionResult> GetAssignments(int facultyId)
        {
            var result = await _facultyService.GetAssignmentsAsync(facultyId);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{facultyId}/assignments")]
        [Authorize(Policy = Permissions.Faculty.ManageAssignments)]
        public async Task<IActionResult> CreateAssignment(int facultyId, [FromBody] CreateAssignmentDto request)
        {
            var result = await _facultyService.CreateAssignmentAsync(facultyId, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("assignments/{assignmentId}")]
        [Authorize(Policy = Permissions.Faculty.ManageAssignments)]
        public async Task<IActionResult> DeleteAssignment(int assignmentId, [FromQuery] string assignmentType)
        {
            var result = await _facultyService.DeleteAssignmentAsync(assignmentId, assignmentType);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("assignments/{assignmentId}/deactivate")]
        [Authorize(Policy = Permissions.Faculty.ManageAssignments)]
        public async Task<IActionResult> DeactivateAssignment(int assignmentId, [FromQuery] string assignmentType)
        {
            var result = await _facultyService.DeactivateAssignmentAsync(assignmentId, assignmentType);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("assignments/{assignmentId}/reactivate")]
        [Authorize(Policy = Permissions.Faculty.ManageAssignments)]
        public async Task<IActionResult> ReactivateAssignment(int assignmentId, [FromQuery] string assignmentType)
        {
            var result = await _facultyService.ReactivateAssignmentAsync(assignmentId, assignmentType);
            return StatusCode(result.StatusCode, result);
        }
    }
}
