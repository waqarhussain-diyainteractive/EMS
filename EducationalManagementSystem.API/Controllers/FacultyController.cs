using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Enums;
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
        private readonly ITradeService _tradeService;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public FacultyController(IFacultyService facultyService, ITradeService tradeService, IWebHostEnvironment webHostEnvironment)
        {
            _facultyService = facultyService;
            _tradeService = tradeService;
            _webHostEnvironment = webHostEnvironment;
        }

        // --- Admin Endpoints (For SuperAdmin and Admin roles) ---

        [HttpGet]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> GetAllFaculty([FromQuery] PaginationFilter filter)
        {
            var result = await _facultyService.GetAllFacultyAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> GetFacultyById(int id)
        {
            var result = await _facultyService.GetFacultyByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> CreateFaculty([FromForm] CreateFacultyDto request)
        {
            var result = await _facultyService.CreateFacultyAsync(request);
            return StatusCode(result.StatusCode, result);
        }
        
        [HttpPut("{id}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> UpdateFaculty(int id, [FromForm] UpdateFacultyDto request)
        {
            var result = await _facultyService.UpdateFacultyAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> DeleteFaculty(int id)
        {
            var result = await _facultyService.DeleteFacultyAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("bulk-upload")]
        public async Task<IActionResult> BulkUploadFaculty(IFormFile file)
        {
            var result = await _facultyService.BulkUploadFacultyAsync(file);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("template")]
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
    }
}
