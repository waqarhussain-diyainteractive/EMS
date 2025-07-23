using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;

namespace EducationalManagementSystem.Infrastructure.Repositories
{
    public class ExaminationBoardTradeRepository : GenericRepository<ExaminationBoardTrade>, IExaminationBoardTradeRepository
    {
        public ExaminationBoardTradeRepository(ApplicationDbContext context) : base(context) { }
    }
}
