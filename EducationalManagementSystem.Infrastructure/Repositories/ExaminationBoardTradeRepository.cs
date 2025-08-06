using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class ExaminationBoardTradeRepository : GenericRepository<ExaminationBoardTrade>, IExaminationBoardTradeRepository
    {
        public ExaminationBoardTradeRepository(ApplicationDbContext context) : base(context) { }

        public async Task<List<ExaminationBoardTrade>> GetAllWithDetailsAsync()
        {
            return await _context.ExaminationBoardTrades
                .Include(ebt => ebt.Trade)
                .Include(ebt => ebt.ExaminationBoard)
                .ToListAsync();
        }
    }
}
