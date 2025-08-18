using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.DTOs.Consumable;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ConsumableUsageController : ControllerBase
    {
        private readonly IConsumableUsageService _usageService;

        public ConsumableUsageController(IConsumableUsageService usageService)
        {
            _usageService = usageService;
        }

        [HttpPost("record")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)},{nameof(UserRole.Faculty)}")]
        public async Task<IActionResult> RecordUsage([FromBody] RecordConsumableUsageDto request)
        {
            var result = await _usageService.RecordUsageAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("report")]
        [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
        public async Task<IActionResult> GetUsageReport([FromQuery] ConsumableUsageFilter filter)
        {
            var result = await _usageService.GetUsageReportAsync(filter);
            return StatusCode(result.StatusCode, result);
        }
    }
}
