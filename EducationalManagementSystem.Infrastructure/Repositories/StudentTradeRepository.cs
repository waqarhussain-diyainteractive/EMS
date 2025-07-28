using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class StudentTradeRepository : GenericRepository<StudentTrade>, IStudentTradeRepository
    {
        public StudentTradeRepository(ApplicationDbContext context) : base(context)
        {
        }

        // --- NEW METHOD IMPLEMENTATION ---
        public async Task<StudentTrade?> GetEnrollmentByIdWithDetailsAsync(int id)
        {
            return await _context.StudentTrades
                .Include(st => st.TradeBatch)
                    .ThenInclude(tb => tb.ExaminationBoardTrade)
                        .ThenInclude(ebt => ebt.Trade)
                .Include(st => st.TradeBatch)
                    .ThenInclude(tb => tb.ExaminationBoardTrade)
                        .ThenInclude(ebt => ebt.ExaminationBoard)
                .FirstOrDefaultAsync(st => st.Id == id);
        }
    }
}
