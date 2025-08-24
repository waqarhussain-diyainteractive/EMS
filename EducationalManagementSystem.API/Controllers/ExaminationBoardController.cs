using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.ExaminationBoard;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationalManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExaminationBoardController : ControllerBase
    {
        private readonly IExaminationBoardService _boardService;

        public ExaminationBoardController(IExaminationBoardService boardService)
        {
            _boardService = boardService;
        }

        [HttpPost]
        [Authorize(Policy = Permissions.Boards.Create)]
        public async Task<IActionResult> CreateBoard([FromBody] CreateBoardDto request)
        {
            var result = await _boardService.CreateBoardAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet]
        [Authorize(Policy = Permissions.Boards.View)]
        public async Task<IActionResult> GetAllBoards([FromQuery] PaginationFilter filter)
        {
            var result = await _boardService.GetAllBoardsAsync(filter);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = Permissions.Boards.View)]
        public async Task<IActionResult> GetBoardById(int id)
        {
            var result = await _boardService.GetBoardByIdAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = Permissions.Boards.Edit)]
        public async Task<IActionResult> UpdateBoard(int id, [FromBody] UpdateBoardDto request)
        {
            var result = await _boardService.UpdateBoardAsync(id, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = Permissions.Boards.Delete)]
        public async Task<IActionResult> DeleteBoard(int id)
        {
            var result = await _boardService.DeleteBoardAsync(id);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("{boardId}/trades")]
        [Authorize(Policy = Permissions.Boards.AssignTradeToBoard)]
        public async Task<IActionResult> AssignTradeToBoard(int boardId, [FromBody] AssignTradeToBoardDto request)
        {
            var result = await _boardService.AssignTradeToBoardAsync(boardId, request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("trade-list")]
        [Authorize(Policy = Permissions.Boards.BoardTradeList)]
        public async Task<IActionResult> GetBoardTradeList()
        {
            var result = await _boardService.GetBoardTradeListAsync();
            return StatusCode(result.StatusCode, result);
        }
    }
}
