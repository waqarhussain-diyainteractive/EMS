using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class StudentFeedbackRepository : GenericRepository<StudentFeedback>, IStudentFeedbackRepository
    {
        public StudentFeedbackRepository(ApplicationDbContext context) : base(context) { }

        private IQueryable<StudentFeedback> GetQueryWithDetails()
        {
            // This query is now more complex, but very efficient.
            // It fetches all necessary details for the FeedbackDto.
            return _context.StudentFeedbacks
                .Include(f => f.StudentTrade)
                    .ThenInclude(st => st.StudentProfile)
                .Include(f => f.StudentTrade)
                    .ThenInclude(st => st.TradeBatch)
                        .ThenInclude(tb => tb.ExaminationBoardTrade)
                            .ThenInclude(ebt => ebt.Trade)
                .Include(f => f.StudentTrade)
                    .ThenInclude(st => st.TradeBatch)
                        .ThenInclude(tb => tb.ExaminationBoardTrade)
                            .ThenInclude(ebt => ebt.ExaminationBoard);
        }

        public async Task<bool> HasSubmittedFeedbackForEnrollmentAsync(int studentTradeId)
        {
            // --- THIS IS THE FIX ---
            // This check is now simple, efficient, and correct.
            return await _context.StudentFeedbacks.AnyAsync(f => f.StudentTradeId == studentTradeId);
        }

        public async Task<List<StudentFeedback>> GetAllWithDetailsAsync()
        {
            return await GetQueryWithDetails().ToListAsync();
        }

        public async Task<StudentFeedback?> GetByIdWithDetailsAsync(int id)
        {
            return await GetQueryWithDetails().FirstOrDefaultAsync(f => f.Id == id);
        }
    }
}
