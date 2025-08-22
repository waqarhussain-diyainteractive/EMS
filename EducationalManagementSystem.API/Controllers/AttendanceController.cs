using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Attendance;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        [HttpGet("sheet")]
        [Authorize(Policy = Permissions.Attendance.Mark)]
        public async Task<IActionResult> GetSheet(int tradeBatchId, DateTime date)
        {
            var result = await _attendanceService.GetAttendanceSheetAsync(tradeBatchId, DateOnly.FromDateTime(date));
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("mark")]
        [Authorize(Policy = Permissions.Attendance.Mark)]
        public async Task<IActionResult> Mark([FromBody] MarkAttendanceDto request)
        {
            var result = await _attendanceService.MarkAttendanceAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("report")]
        [Authorize(Policy = Permissions.Reports.ViewAttendance)]
        public async Task<IActionResult> GetAdminReport([FromQuery] AttendanceReportFilter filter)
        {
            var result = await _attendanceService.GetAdminAttendanceReportAsync(filter);
            return StatusCode(result.StatusCode, result);
        }
    }
}
