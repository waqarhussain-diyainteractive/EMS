using EducationalManagementSystem.Shared.DTOs.Trade;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.Services
{
    public interface ITradeService
    {
        Task<ApiResponse<TradeDto>> CreateTradeAsync(CreateTradeDto request);
        Task<ApiResponse<List<TradeDto>>> GetAllTradesAsync(PaginationFilter filter);
        Task<ApiResponse<TradeDto>> GetTradeByIdAsync(int id);
        Task<ApiResponse<TradeDto>> UpdateTradeAsync(int id, UpdateTradeDto request);
        Task<ApiResponse> DeleteTradeAsync(int id);
    }
}
