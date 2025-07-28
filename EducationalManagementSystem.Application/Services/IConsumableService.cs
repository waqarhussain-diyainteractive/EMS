using EducationalManagementSystem.Shared.DTOs.Common;
using EducationalManagementSystem.Shared.DTOs.Consumable;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Http;

namespace EducationalManagementSystem.Application.Services
{
    public interface IConsumableService
    {
        Task<ApiResponse<ConsumableDto>> CreateConsumableAsync(CreateConsumableDto request);
        Task<ApiResponse<List<ConsumableDto>>> GetAllConsumablesAsync(PaginationFilter filter);
        Task<ApiResponse<ConsumableDto>> GetConsumableByIdAsync(int id);
        Task<ApiResponse<ConsumableDto>> UpdateConsumableAsync(int id, UpdateConsumableDto request);
        Task<ApiResponse> DeleteConsumableAsync(int id);
        Task<ApiResponse<ConsumableDto>> AddStockAsync(int id, AddStockDto request);
        Task<ApiResponse<BulkUploadResponseDto>> BulkUploadConsumablesAsync(IFormFile file);
    }
}
