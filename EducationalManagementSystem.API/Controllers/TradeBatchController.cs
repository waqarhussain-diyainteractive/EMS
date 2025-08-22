using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.TradeBatch;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TradeBatchController : ControllerBase
    {
        private readonly ITradeBatchService _batchService;

        public TradeBatchController(ITradeBatchService batchService)
        {
            _batchService = batchService;
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Batches.Create)]
        public async Task<IActionResult> CreateBatch([FromBody] CreateTradeBatchDto request)
        {
            var result = await _batchService.CreateBatchAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Batches.View)]
        public async Task<IActionResult> GetAllBatches([FromQuery] PaginationFilter filter)
        {
            var result = await _batchService.GetAllBatchesAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Permissions.Batches.View)]
        public async Task<IActionResult> GetBatchById(int id)
        {
            var result = await _batchService.GetBatchByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.Batches.Edit)]
        public async Task<IActionResult> UpdateBatch(int id, [FromBody] UpdateTradeBatchDto request)
        {
            var result = await _batchService.UpdateBatchAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = Permissions.Batches.Delete)]
        public async Task<IActionResult> DeleteBatch(int id)
        {
            var result = await _batchService.DeleteBatchAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
