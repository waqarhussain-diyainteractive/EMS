using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class FeeTransactionRepository : GenericRepository<FeeTransaction>, IFeeTransactionRepository
    {
        public FeeTransactionRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
