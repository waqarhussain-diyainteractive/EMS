using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class ConsumableUsageRepository : GenericRepository<ConsumableUsage>, IConsumableUsageRepository
    {
        public ConsumableUsageRepository(ApplicationDbContext context) : base(context) { }

        private IQueryable<ConsumableUsage> GetQueryWithDetails()
        {
            return _context.ConsumableUsages
                .Include(cu => cu.Consumable)
                .Include(cu => cu.Faculty)
                    .ThenInclude(f => f.User)
                        .ThenInclude(u => u.Role) // Ensure Role is loaded for the name
                .Include(cu => cu.TradeBatch)
                    .ThenInclude(tb => tb.ExaminationBoardTrade)
                        .ThenInclude(ebt => ebt.Trade)
                .Include(cu => cu.TradeBatch)
                    .ThenInclude(tb => tb.ExaminationBoardTrade)
                        .ThenInclude(ebt => ebt.ExaminationBoard)
                .AsSplitQuery(); // This is the key to solving the data duplication issue
        }

        public async Task<List<ConsumableUsage>> GetAllWithDetailsAsync()
        {
            return await GetQueryWithDetails().ToListAsync();
        }

        // --- THIS IS THE FIX ---
        // Add the implementation for the new method.
        public async Task<ConsumableUsage?> GetByIdWithDetailsAsync(int id)
        {
            return await GetQueryWithDetails().FirstOrDefaultAsync(cu => cu.Id == id);
        }
        // --- END OF FIX ---
    }
}
