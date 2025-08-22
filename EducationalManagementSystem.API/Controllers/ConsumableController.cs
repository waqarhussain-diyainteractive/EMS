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
    public class ConsumableController : ControllerBase
    {
        private readonly IConsumableService _consumableService;

        public ConsumableController(IConsumableService consumableService)
        {
            _consumableService = consumableService;
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Inventory.Create)]
        public async Task<IActionResult> CreateConsumable([FromBody] CreateConsumableDto request)
        {
            var result = await _consumableService.CreateConsumableAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Inventory.View)]
        public async Task<IActionResult> GetAllConsumables([FromQuery] PaginationFilter filter)
        {
            var result = await _consumableService.GetAllConsumablesAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Permissions.Inventory.View)]
        public async Task<IActionResult> GetConsumableById(int id)
        {
            var result = await _consumableService.GetConsumableByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.Inventory.Edit)]
        public async Task<IActionResult> UpdateConsumable(int id, [FromBody] UpdateConsumableDto request)
        {
            var result = await _consumableService.UpdateConsumableAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = Permissions.Inventory.Delete)]
        public async Task<IActionResult> DeleteConsumable(int id)
        {
            var result = await _consumableService.DeleteConsumableAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{id}/add-stock")]
        [Authorize(Policy = Permissions.Inventory.AddStock)]
        public async Task<IActionResult> AddStock(int id, [FromBody] AddStockDto request)
        {
            var result = await _consumableService.AddStockAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("bulk-upload")]
        [Authorize(Policy = Permissions.Inventory.Create)]
        public async Task<IActionResult> BulkUploadConsumables(IFormFile file)
        {
            var result = await _consumableService.BulkUploadConsumablesAsync(file);
            return StatusCode(result.StatusCode, result);
        }
    }
}
