using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface IFeeTransactionRepository : IGenericRepository<FeeTransaction>
    {
        // We can add specific query methods here later if needed, e.g., GetTransactionsForStudent()
    }
}
