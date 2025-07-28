using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.Constants;
using EducationalManagementSystem.Shared.DTOs.Consumable;
using EducationalManagementSystem.Shared.Models;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Security.Claims;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class ConsumableUsageService : IConsumableUsageService
    {
        private readonly IConsumableUsageRepository _usageRepository;
        private readonly IConsumableRepository _consumableRepository;
        private readonly IFacultyRepository _facultyRepository;
        private readonly ITradeBatchRepository _tradeBatchRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ApplicationDbContext _context; // For transaction

        public ConsumableUsageService(
            IConsumableUsageRepository usageRepository,
            IConsumableRepository consumableRepository,
            IFacultyRepository facultyRepository,
            ITradeBatchRepository tradeBatchRepository,
            IHttpContextAccessor httpContextAccessor,
            ApplicationDbContext context) // Add context
        {
            _usageRepository = usageRepository;
            _consumableRepository = consumableRepository;
            _facultyRepository = facultyRepository;
            _tradeBatchRepository = tradeBatchRepository;
            _httpContextAccessor = httpContextAccessor;
            _context = context; // Add context
        }

        public async Task<ApiResponse<ConsumableUsageDto>> RecordUsageAsync(RecordConsumableUsageDto request)
        {
            var (currentUserId, userType) = GetCurrentUserDetails();
            if (currentUserId == null || userType != "Staff")
                return new ApiResponse<ConsumableUsageDto> { Success = false, Message = "Invalid token.", StatusCode = (int)HttpStatusCode.Unauthorized };

            var facultyProfile = (await _facultyRepository.FindAsync(f => f.UserId == currentUserId.Value)).FirstOrDefault();
            if (facultyProfile == null)
                return new ApiResponse<ConsumableUsageDto> { Success = false, Message = "Only faculty members can record consumable usage.", StatusCode = (int)HttpStatusCode.Forbidden };

            var consumable = await _consumableRepository.GetByIdAsync(request.ConsumableId);
            if (consumable == null)
                return new ApiResponse<ConsumableUsageDto> { Success = false, Message = "Consumable not found.", StatusCode = (int)HttpStatusCode.NotFound };

            if (consumable.StockQuantity < request.QuantityUsed)
                return new ApiResponse<ConsumableUsageDto> { Success = false, Message = "Insufficient stock quantity.", StatusCode = (int)HttpStatusCode.BadRequest };

            var tradeBatch = await _tradeBatchRepository.GetBatchByIdWithDetailsAsync(request.TradeBatchId);
            if (tradeBatch == null)
                return new ApiResponse<ConsumableUsageDto> { Success = false, Message = ErrorMessages.BATCH_NOT_FOUND, StatusCode = (int)HttpStatusCode.NotFound };

            var usage = new ConsumableUsage
            {
                ConsumableId = request.ConsumableId,
                FacultyId = facultyProfile.Id,
                TradeBatchId = request.TradeBatchId,
                TradeId = tradeBatch.ExaminationBoardTrade.TradeId,
                QuantityUsed = request.QuantityUsed,
                UsageDate = DateTime.UtcNow,
                Purpose = request.Purpose,
                Remarks = request.Remarks
            };

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                consumable.StockQuantity -= request.QuantityUsed;
                _context.Consumables.Update(consumable);
                _context.ConsumableUsages.Add(usage);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new ApiResponse<ConsumableUsageDto> { Success = false, Message = $"An error occurred: {ex.Message}", StatusCode = (int)HttpStatusCode.InternalServerError };
            }

            var detailedUsage = await _usageRepository.GetByIdWithDetailsAsync(usage.Id);
            return new ApiResponse<ConsumableUsageDto> { Success = true, Data = MapUsageToDto(detailedUsage!), Message = "Usage recorded successfully.", StatusCode = (int)HttpStatusCode.Created };
        }

        public async Task<ApiResponse<List<ConsumableUsageDto>>> GetUsageReportAsync(PaginationFilter filter)
        {
            var usages = await _usageRepository.GetAllWithDetailsAsync();
            var dtos = usages.Select(MapUsageToDto).ToList();
            return new ApiResponse<List<ConsumableUsageDto>> { Success = true, Data = dtos, StatusCode = (int)HttpStatusCode.OK };
        }

        private (int?, string?) GetCurrentUserDetails()
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var userTypeClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue("userType");
            var userId = int.TryParse(userIdClaim, out var id) ? (int?)id : null;
            return (userId, userTypeClaim);
        }

        private ConsumableUsageDto MapUsageToDto(ConsumableUsage usage)
        {
            return new ConsumableUsageDto
            {
                Id = usage.Id,
                ConsumableName = usage.Consumable.Name,
                FacultyName = usage.Faculty.User.Name,
                // --- FIX: Use the correct, fully-loaded navigation path ---
                TradeName = usage.TradeBatch.ExaminationBoardTrade.Trade.Name,
                BatchNumber = usage.TradeBatch.BatchNumber,
                QuantityUsed = usage.QuantityUsed,
                UsageDate = usage.UsageDate,
                Purpose = usage.Purpose,
                Remarks = usage.Remarks
            };
        }
    }
}
