using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class ConsumableRepository : GenericRepository<Consumable>, IConsumableRepository
    {
        public ConsumableRepository(ApplicationDbContext context) : base(context) { }
    }
}
