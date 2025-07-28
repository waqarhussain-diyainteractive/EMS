using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface ITradeBatchRepository : IGenericRepository<TradeBatch>
    {
        Task<List<TradeBatch>> GetAllBatchesWithDetailsAsync();
        Task<TradeBatch?> GetBatchByIdWithDetailsAsync(int id);
    }
}
