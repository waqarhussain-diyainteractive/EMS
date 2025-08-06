using EducationalManagementSystem.Shared.DTOs.TradeBatch;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.Services
{
    public interface ITradeBatchService
    {
        Task<ApiResponse<TradeBatchDto>> CreateBatchAsync(CreateTradeBatchDto request);
        Task<ApiResponse<List<TradeBatchDto>>> GetAllBatchesAsync(PaginationFilter filter);
        Task<ApiResponse<TradeBatchDto>> GetBatchByIdAsync(int id);
        Task<ApiResponse<TradeBatchDto>> UpdateBatchAsync(int id, UpdateTradeBatchDto request);
        Task<ApiResponse> DeleteBatchAsync(int id);
    }
}
