using EducationalManagementSystem.Application.IRepositories;
using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Domain.Enums;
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
        private readonly ApplicationDbContext _context;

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
            // 1. Get current user's ID and Role from their token
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRoleClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Role);

            if (!int.TryParse(userIdClaim, out var currentUserId) || string.IsNullOrEmpty(userRoleClaim))
            {
                return new ApiResponse<ConsumableUsageDto> { Success = false, Message = "Invalid user token.", StatusCode = (int)HttpStatusCode.Unauthorized };
            }

            // 2. Check if the user's role is one of the allowed roles
            var allowedRoles = new[] { nameof(Domain.Enums.UserRole.SuperAdmin), nameof(Domain.Enums.UserRole.Admin), nameof(Domain.Enums.UserRole.Faculty) };
            if (!allowedRoles.Contains(userRoleClaim))
            {
                return new ApiResponse<ConsumableUsageDto> { Success = false, Message = "You are not authorized to record consumable usage.", StatusCode = (int)HttpStatusCode.Forbidden };
            }

            Faculty? facultyProfile;

            // 3. Determine which Faculty profile to associate with the record
            if (userRoleClaim == nameof(Domain.Enums.UserRole.Faculty))
            {
                // If the user is a Faculty, find their specific profile
                facultyProfile = (await _facultyRepository.FindAsync(f => f.UserId == currentUserId)).FirstOrDefault();
                if (facultyProfile == null)
                {
                    return new ApiResponse<ConsumableUsageDto> { Success = false, Message = "Your faculty profile could not be found.", StatusCode = (int)HttpStatusCode.Forbidden };
                }
            }
            else
            {
                // If the user is an Admin or SuperAdmin, they record usage on behalf of the institution.
                // We'll associate it with the first available faculty member as the recording party.
                // A potential enhancement is to create a dedicated "System" or "Admin" faculty profile.
                facultyProfile = (await _facultyRepository.GetAllAsync()).FirstOrDefault();
                if (facultyProfile == null)
                {
                    return new ApiResponse<ConsumableUsageDto> { Success = false, Message = "No faculty members exist in the system to record usage against.", StatusCode = (int)HttpStatusCode.BadRequest };
                }
            }

            // 4. Proceed with the rest of the validation and logic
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
                FacultyId = facultyProfile.Id, // Use the determined faculty ID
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

        public async Task<ApiResponse<List<ConsumableUsageDto>>> GetUsageReportAsync(ConsumableUsageFilter filter)
        {
            var result = await _usageRepository.GetPaginatedUsageReportAsync(filter);
            var dtos = result.Data.Select(MapUsageToDto).ToList();
            var paginationInfo = new PaginationInfo
            {
                TotalRecords = result.TotalRecords,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalPages = (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize),
                HasPreviousPage = filter.PageNumber > 1,
                HasNextPage = filter.PageNumber < (int)Math.Ceiling(result.TotalRecords / (double)filter.PageSize)
            };
            return new ApiResponse<List<ConsumableUsageDto>> { Success = true, Data = dtos, Pagination = paginationInfo, StatusCode = (int)HttpStatusCode.OK };
        }

        private ConsumableUsageDto MapUsageToDto(ConsumableUsage usage)
        {
            return new ConsumableUsageDto
            {
                Id = usage.Id,
                ConsumableName = usage.Consumable.Name,
                FacultyName = usage.Faculty.User.Name,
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
