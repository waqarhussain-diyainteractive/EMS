using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.DTOs.ExaminationBoard;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.Services
{
    public interface IExaminationBoardService
    {
        Task<ApiResponse<BoardDto>> CreateBoardAsync(CreateBoardDto request);
        Task<ApiResponse<List<BoardDto>>> GetAllBoardsAsync(PaginationFilter filter);
        Task<ApiResponse<BoardDto>> GetBoardByIdAsync(int id);
        Task<ApiResponse<BoardDto>> UpdateBoardAsync(int id, UpdateBoardDto request);
        Task<ApiResponse> DeleteBoardAsync(int id);
        Task<ApiResponse<ExaminationBoardTradeDto>> AssignTradeToBoardAsync(int boardId, AssignTradeToBoardDto request);
        Task<ApiResponse<List<BoardTradeListDto>>> GetBoardTradeListAsync();
    }
}
