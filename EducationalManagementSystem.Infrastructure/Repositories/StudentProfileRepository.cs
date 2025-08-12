using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class StudentProfileRepository : GenericRepository<StudentProfile>, IStudentProfileRepository
    {
        public StudentProfileRepository(ApplicationDbContext context) : base(context) { }

        public async Task<List<StudentProfile>> GetAllStudentsWithUserAsync()
        {
            return await _context.StudentProfiles
                .Include(p => p.StudentUser)
                .Include(p => p.Documents)
                .Include(p => p.StudentTrades)
                    .ThenInclude(st => st.TradeBatch)
                        .ThenInclude(tb => tb.ExaminationBoardTrade)
                            .ThenInclude(ebt => ebt.Trade)
                .Include(p => p.StudentTrades)
                    .ThenInclude(st => st.TradeBatch)
                        .ThenInclude(tb => tb.ExaminationBoardTrade)
                            .ThenInclude(ebt => ebt.ExaminationBoard)
                .ToListAsync();
        }

        public async Task<StudentProfile?> GetStudentByIdWithUserAsync(int id)
        {
            return await _context.StudentProfiles
                .Include(p => p.StudentUser)
                .Include(p => p.Documents)
                .Include(p => p.StudentTrades)
                    .ThenInclude(st => st.TradeBatch)
                        .ThenInclude(tb => tb.ExaminationBoardTrade)
                            .ThenInclude(ebt => ebt.Trade)
                .Include(p => p.StudentTrades)
                    .ThenInclude(st => st.TradeBatch)
                        .ThenInclude(tb => tb.ExaminationBoardTrade)
                            .ThenInclude(ebt => ebt.ExaminationBoard)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> IsCNICUniqueAsync(string? cnic)
        {
            if (string.IsNullOrWhiteSpace(cnic))
            {
                return true;
            }
            return !await _context.StudentProfiles.IgnoreQueryFilters().AnyAsync(s => s.CNIC == cnic);
        }
    }
}
