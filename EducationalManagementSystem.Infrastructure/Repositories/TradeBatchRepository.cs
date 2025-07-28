using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class TradeBatchRepository : GenericRepository<TradeBatch>, ITradeBatchRepository
    {
        public TradeBatchRepository(ApplicationDbContext context) : base(context) { }

        public async Task<List<TradeBatch>> GetAllBatchesWithDetailsAsync()
        {
            return await _context.TradeBatches
                .Include(b => b.ExaminationBoardTrade)
                    .ThenInclude(ebt => ebt.Trade)
                .Include(b => b.ExaminationBoardTrade)
                    .ThenInclude(ebt => ebt.ExaminationBoard)
                .ToListAsync();
        }

        public async Task<TradeBatch?> GetBatchByIdWithDetailsAsync(int id)
        {
            return await _context.TradeBatches
                .Include(b => b.ExaminationBoardTrade)
                    .ThenInclude(ebt => ebt.Trade)
                .Include(b => b.ExaminationBoardTrade)
                    .ThenInclude(ebt => ebt.ExaminationBoard)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}
