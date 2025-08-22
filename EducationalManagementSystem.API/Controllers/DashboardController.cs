using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Shared.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("data")]
        [Authorize(Policy = Permissions.Dashboard.View)]
        public async Task<IActionResult> GetData()
        {
            var result = await _dashboardService.GetDashboardDataAsync();
            return StatusCode(result.StatusCode, result);
        }
    }
}