using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class TradeConsumableRepository : GenericRepository<TradeConsumable>, ITradeConsumableRepository
    {
        public TradeConsumableRepository(ApplicationDbContext context) : base(context) { }
    }
}
