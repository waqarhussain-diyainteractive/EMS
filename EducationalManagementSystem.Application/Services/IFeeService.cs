using EducationalManagementSystem.Shared.DTOs.Fee;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.Services
{
    public interface IFeeService
    {
        Task<ApiResponse<FeeTransactionDto>> RecordPaymentAsync(RecordPaymentDto request);
        // We can add methods like GetStudentFeeHistoryAsync(int studentProfileId) later
    }
}
