using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Shared.DTOs.ExaminationBoard;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{nameof(UserRole.SuperAdmin)},{nameof(UserRole.Admin)}")]
    public class ExaminationBoardController : ControllerBase
    {
        private readonly IExaminationBoardService _boardService;

        public ExaminationBoardController(IExaminationBoardService boardService)
        {
            _boardService = boardService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBoard([FromBody] CreateBoardDto request)
        {
            var result = await _boardService.CreateBoardAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBoards([FromQuery] PaginationFilter filter)
        {
            var result = await _boardService.GetAllBoardsAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBoardById(int id)
        {
            var result = await _boardService.GetBoardByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBoard(int id, [FromBody] UpdateBoardDto request)
        {
            var result = await _boardService.UpdateBoardAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBoard(int id)
        {
            var result = await _boardService.DeleteBoardAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{boardId}/trades")]
        public async Task<IActionResult> AssignTradeToBoard(int boardId, [FromBody] AssignTradeToBoardDto request)
        {
            var result = await _boardService.AssignTradeToBoardAsync(boardId, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("trade-list")]
        public async Task<IActionResult> GetBoardTradeList()
        {
            var result = await _boardService.GetBoardTradeListAsync();
            return StatusCode(result.StatusCode, result);
        }
    }
}
