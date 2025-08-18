using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface IConsumableUsageRepository : IGenericRepository<ConsumableUsage>
    {
        Task<ConsumableUsage?> GetByIdWithDetailsAsync(int id);
        Task<PaginatedResult<ConsumableUsage>> GetPaginatedUsageReportAsync(ConsumableUsageFilter filter);
    }
}
