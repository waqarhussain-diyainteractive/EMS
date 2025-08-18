using EducationalManagementSystem.Shared.DTOs.Consumable;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.Services
{
    public interface IConsumableUsageService
    {
        Task<ApiResponse<ConsumableUsageDto>> RecordUsageAsync(RecordConsumableUsageDto request);
        Task<ApiResponse<List<ConsumableUsageDto>>> GetUsageReportAsync(ConsumableUsageFilter filter);
    }
}
