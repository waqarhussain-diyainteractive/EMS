using EducationalManagementSystem.Shared.DTOs.Fee;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.Services
{
    public interface IFeeService
    {
        Task<ApiResponse<FeeTransactionDto>> RecordPaymentAsync(RecordPaymentDto request);
        Task<ApiResponse<List<FeeTransactionDto>>> GetAllTransactionsAsync(FeeTransactionFilter filter);
        Task<ApiResponse<FeeTransactionDto>> UpdateTransactionAsync(int id, UpdateFeeTransactionDto request);
        Task<ApiResponse> DeleteTransactionAsync(int id);
    }
}
