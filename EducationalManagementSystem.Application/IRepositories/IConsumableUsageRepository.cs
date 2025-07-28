using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface IConsumableUsageRepository : IGenericRepository<ConsumableUsage>
    {
        Task<List<ConsumableUsage>> GetAllWithDetailsAsync();
        Task<ConsumableUsage?> GetByIdWithDetailsAsync(int id);
    }
}
