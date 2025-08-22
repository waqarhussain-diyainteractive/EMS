using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Shared.Constants;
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
        [Authorize(Policy = "Inventory.RecordUsage")]
        public async Task<IActionResult> RecordUsage([FromBody] RecordConsumableUsageDto request)
        {
            var result = await _usageService.RecordUsageAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("report")]
        [Authorize(Policy = Permissions.Reports.ViewUsage)]
        public async Task<IActionResult> GetUsageReport([FromQuery] ConsumableUsageFilter filter)
        {
            var result = await _usageService.GetUsageReportAsync(filter);
            return StatusCode(result.StatusCode, result);
        }
    }
}
