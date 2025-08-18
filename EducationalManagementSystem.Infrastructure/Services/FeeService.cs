using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Fee;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class FeeService : IFeeService
    {
        private readonly IStudentProfileRepository _studentProfileRepository;
        private readonly IFeeTransactionRepository _feeTransactionRepository;
        private readonly ApplicationDbContext _context;

        public FeeService(
            IStudentProfileRepository studentProfileRepository,
            IFeeTransactionRepository feeTransactionRepository,
            ApplicationDbContext context)
        {
            _studentProfileRepository = studentProfileRepository;
            _feeTransactionRepository = feeTransactionRepository;
            _context = context;
        }

        public async Task<ApiResponse<FeeTransactionDto>> RecordPaymentAsync(RecordPaymentDto request)
        {
            var studentProfile = await _studentProfileRepository.GetStudentByIdWithUserAsync(request.StudentProfileId);
            if (studentProfile == null)
            {
                return new ApiResponse<FeeTransactionDto> { Success = false, Message = ErrorMessages.STUDENT_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Step 1: Check if this is an Admission Fee payment to trigger activation
                if (request.FeeType == Domain.Enums.FeeType.AdmissionFee)
                {
                    // Assign GR Number if it doesn't exist
                    if (string.IsNullOrEmpty(studentProfile.GRNumber))
                    {
                        studentProfile.GRNumber = await GenerateNextGrNumberAsync();
                    }

                    // Activate the student's user account if it's inactive
                    if (!studentProfile.StudentUser.IsActive)
                    {
                        studentProfile.StudentUser.IsActive = true;
                    }

                    studentProfile.IsFeePaid = true;
                    studentProfile.Status = Domain.Enums.StudentStatus.Active;
                }

                // Step 2: Create the Fee Transaction record
                var feeTransaction = new FeeTransaction
                {
                    StudentProfileId = request.StudentProfileId,
                    FeeType = request.FeeType,
                    Amount = request.Amount,
                    DiscountAmount = request.DiscountAmount,
                    FinalAmount = request.Amount - (request.DiscountAmount ?? 0),
                    PaymentDate = DateTime.UtcNow,
                    PaymentMethod = request.PaymentMethod,
                    TransactionReference = request.TransactionReference,
                    Status = Domain.Enums.PaymentStatus.Completed,
                    Remarks = request.Remarks
                };
                _context.FeeTransactions.Add(feeTransaction);

                // Step 3: Save all changes and commit the transaction
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new ApiResponse<FeeTransactionDto>
                {
                    Success = true,
                    Data = MapTransactionToDto(feeTransaction, studentProfile.Name),
                    Message = "Payment recorded successfully. Student account updated.",
                    StatusCode = (int)HttpStatusCode.Created
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<FeeTransactionDto> { Success = false, Message = $"An error occurred: {ex.Message}", StatusCode = (int)HttpStatusCode.InternalServerError };
            }
        }

        public async Task<ApiResponse<List<FeeTransactionDto>>> GetAllTransactionsAsync(FeeTransactionFilter filter)
        {
            var result = await _feeTransactionRepository.GetPaginatedTransactionsAsync(filter);
            var dtos = result.Data.Select(t => MapTransactionToDto(t, t.StudentProfile.Name)).ToList();
            var paginationInfo = new PaginationInfo
            {
                TotalRecords = result.TotalRecords,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize),
                HasPreviousPage = filter.PageNumber > 1,
                HasNextPage = filter.PageNumber < (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize)
            };
            return new ApiResponse<List<FeeTransactionDto>> { Success = true, Data = dtos, Pagination = paginationInfo, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse<FeeTransactionDto>> UpdateTransactionAsync(int id, UpdateFeeTransactionDto request)
        {
            var transaction = await _feeTransactionRepository.GetByIdAsync(id);
            if (transaction == null)
                return new ApiResponse<FeeTransactionDto> { Success = false, Message = "Fee transaction not found.", StatusCode = (int)HttpStatusCode.NotFound };

            transaction.Amount = request.Amount;
            transaction.DiscountAmount = request.DiscountAmount;
            transaction.FinalAmount = request.Amount - (request.DiscountAmount ?? 0);
            transaction.PaymentMethod = request.PaymentMethod;
            transaction.TransactionReference = request.TransactionReference;
            transaction.Remarks = request.Remarks;
            transaction.Status = request.Status;

            await _feeTransactionRepository.UpdateAsync(transaction);

            var studentProfile = await _studentProfileRepository.GetByIdAsync(transaction.StudentProfileId);
            return new ApiResponse<FeeTransactionDto> { Success = true, Data = MapTransactionToDto(transaction, studentProfile.Name), Message = SuccessMessages.UPDATED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        public async Task<ApiResponse> DeleteTransactionAsync(int id)
        {
            var transaction = await _feeTransactionRepository.GetByIdAsync(id);
            if (transaction == null)
                return new ApiResponse { Success = false, Message = "Fee transaction not found.", StatusCode = (int)HttpStatusCode.NotFound };

            // Be cautious with this. Deleting financial records is often not recommended.
            // A soft delete (IsDeleted flag) might be a better long-term solution.
            await _feeTransactionRepository.DeleteAsync(transaction);
            return new ApiResponse { Success = true, Message = SuccessMessages.DELETED_SUCCESS, StatusCode = (int)HttpStatusCode.OK };
        }

        private async Task<string> GenerateNextGrNumberAsync()
        {
            var currentYear = DateTime.UtcNow.Year;
            var yearPrefix = $"{currentYear}-";

            var lastGrNumber = await _context.StudentProfiles
                .Where(s => s.GRNumber != null && s.GRNumber.StartsWith(yearPrefix))
                .OrderByDescending(s => s.GRNumber)
                .Select(s => s.GRNumber)
                .FirstOrDefaultAsync();

            int nextSequence = 1;
            if (lastGrNumber != null)
            {
                var sequencePart = lastGrNumber.Substring(yearPrefix.Length);
                if (int.TryParse(sequencePart, out var lastSequence))
                {
                    nextSequence = lastSequence + 1;
                }
            }
            return $"{yearPrefix}{nextSequence:D4}"; // Formats as YYYY-0001
        }

        private FeeTransactionDto MapTransactionToDto(FeeTransaction transaction, string studentName)
        {
            return new FeeTransactionDto
            {
                Id = transaction.Id,
                StudentProfileId = transaction.StudentProfileId,
                StudentName = studentName,
                FeeType = transaction.FeeType,
                Amount = transaction.Amount,
                DiscountAmount = transaction.DiscountAmount,
                FinalAmount = transaction.FinalAmount,
                PaymentDate = transaction.PaymentDate,
                PaymentMethod = transaction.PaymentMethod,
                TransactionReference = transaction.TransactionReference,
                Status = transaction.Status,
                Remarks = transaction.Remarks
            };
        }
    }
}
