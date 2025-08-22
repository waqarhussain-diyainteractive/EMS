using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Trade;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TradeController : ControllerBase
    {
        private readonly ITradeService _tradeService;

        public TradeController(ITradeService tradeService)
        {
            _tradeService = tradeService;
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Trades.Create)]
        public async Task<IActionResult> CreateTrade([FromBody] CreateTradeDto request)
        {
            var result = await _tradeService.CreateTradeAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Trades.View)]
        public async Task<IActionResult> GetAllTrades([FromQuery] PaginationFilter filter)
        {
            var result = await _tradeService.GetAllTradesAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Permissions.Trades.View)]
        public async Task<IActionResult> GetTradeById(int id)
        {
            var result = await _tradeService.GetTradeByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.Trades.Edit)]
        public async Task<IActionResult> UpdateTrade(int id, [FromBody] UpdateTradeDto request)
        {
            var result = await _tradeService.UpdateTradeAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = Permissions.Trades.Delete)]
        public async Task<IActionResult> DeleteTrade(int id)
        {
            var result = await _tradeService.DeleteTradeAsync(id);
            return StatusCode(result.StatusCode, result);
        }
    }
}
