using EducationalManagementSystem.Application.Services;
using EducationalManagementSystem.Domain.Enums;
using EducationalManagementSystem.Infrastructure.Data;
using EducationalManagementSystem.Shared.DTOs.Dashboard;
using EducationalManagementSystem.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace EducationalManagementSystem.Infrastructure.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<DashboardDto>> GetDashboardDataAsync()
        {
            var today = DateTime.UtcNow;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

            // Fetch active and upcoming batches in one query
            var relevantBatches = await _context.TradeBatches
                .Where(b => b.Status == BatchStatus.Active || b.Status == BatchStatus.Upcoming)
                .Include(b => b.ExaminationBoardTrade.Trade)
                .Select(b => new BatchDetailDto
                {
                    Id = b.Id,
                    BatchNumber = b.BatchNumber,
                    TradeName = b.ExaminationBoardTrade.Trade.Name,
                    CurrentStudents = b.CurrentStudents ?? 0,
                    MaxStudents = b.MaxStudents ?? 0,
                    StartDate = b.StartDate ?? default,
                    EndDate = b.EndDate ?? default,
                    Status = b.Status
                })
                .OrderByDescending(b => b.Status)
                .ThenBy(b => b.StartDate)
                .ToListAsync();

            var dashboardData = new DashboardDto
            {
                TotalStudents = await _context.StudentProfiles.CountAsync(),
                TotalStaffUsers = await _context.Users.CountAsync(),
                ActiveTrades = await _context.Trades.CountAsync(t => t.IsActive),
                TotalBoards = await _context.ExaminationBoards.CountAsync(),
                TotalConsumables = await _context.Consumables.CountAsync(),
                TotalFeedbacks = await _context.StudentFeedbacks.CountAsync(),

                CurrentMonthFeeCollection = await _context.FeeTransactions
                    .Where(ft => ft.PaymentDate >= startOfMonth && ft.PaymentDate <= endOfMonth)
                    .SumAsync(ft => ft.FinalAmount),

                // --- NEW: Calculate counts from the fetched list ---
                ActiveBatchesCount = relevantBatches.Count(b => b.Status == BatchStatus.Active),
                UpcomingBatchesCount = relevantBatches.Count(b => b.Status == BatchStatus.Upcoming),
                Batches = relevantBatches
            };

            return new ApiResponse<DashboardDto> { Success = true, Data = dashboardData, StatusCode = (int)HttpStatusCode.OK };
        }
    }
}
