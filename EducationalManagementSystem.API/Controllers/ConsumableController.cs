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
    [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
    public class ConsumableController : ControllerBase
    {
        private readonly IConsumableService _consumableService;

        public ConsumableController(IConsumableService consumableService)
        {
            _consumableService = consumableService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateConsumable([FromBody] CreateConsumableDto request)
        {
            var result = await _consumableService.CreateConsumableAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllConsumables([FromQuery] PaginationFilter filter)
        {
            var result = await _consumableService.GetAllConsumablesAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetConsumableById(int id)
        {
            var result = await _consumableService.GetConsumableByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateConsumable(int id, [FromBody] UpdateConsumableDto request)
        {
            var result = await _consumableService.UpdateConsumableAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteConsumable(int id)
        {
            var result = await _consumableService.DeleteConsumableAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{id}/add-stock")]
        public async Task<IActionResult> AddStock(int id, [FromBody] AddStockDto request)
        {
            var result = await _consumableService.AddStockAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("bulk-upload")]
        public async Task<IActionResult> BulkUploadConsumables(IFormFile file)
        {
            var result = await _consumableService.BulkUploadConsumablesAsync(file);
            return StatusCode(result.StatusCode, result);
        }
    }
}
