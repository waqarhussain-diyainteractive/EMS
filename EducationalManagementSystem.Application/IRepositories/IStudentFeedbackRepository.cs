using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Application.IRepositories
{
    public interface IStudentFeedbackRepository : IGenericRepository<StudentFeedback>
    {
        Task<bool> HasSubmittedFeedbackForEnrollmentAsync(int studentTradeId);
        Task<List<StudentFeedback>> GetAllWithDetailsAsync();
        Task<StudentFeedback?> GetByIdWithDetailsAsync(int id);
    }
}
