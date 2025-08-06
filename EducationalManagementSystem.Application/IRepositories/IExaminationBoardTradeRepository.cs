using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface IExaminationBoardTradeRepository : IGenericRepository<ExaminationBoardTrade> 
    {
        Task<List<ExaminationBoardTrade>> GetAllWithDetailsAsync();
    }
}
