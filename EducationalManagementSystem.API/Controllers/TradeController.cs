using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.DTOs.Consumable;
using EducationalManagementSystem.Shared.DTOs.Trade;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
    public class TradeController : ControllerBase
    {
        private readonly ITradeService _tradeService;

        public TradeController(ITradeService tradeService)
        {
            _tradeService = tradeService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTrade([FromBody] CreateTradeDto request)
        {
            var result = await _tradeService.CreateTradeAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTrades([FromQuery] PaginationFilter filter)
        {
            var result = await _tradeService.GetAllTradesAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTradeById(int id)
        {
            var result = await _tradeService.GetTradeByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTrade(int id, [FromBody] UpdateTradeDto request)
        {
            var result = await _tradeService.UpdateTradeAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTrade(int id)
        {
            var result = await _tradeService.DeleteTradeAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{id}/consumables")]
        public async Task<IActionResult> AssignConsumableToTrade(int id, [FromBody] AssignConsumableToTradeDto request)
        {
            var result = await _tradeService.AssignConsumableToTradeAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }
    }
}
