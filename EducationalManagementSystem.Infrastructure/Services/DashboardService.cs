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

                ActiveBatches = await _context.TradeBatches
                    .Where(b => b.Status == BatchStatus.Active)
                    .Include(b => b.ExaminationBoardTrade.Trade)
                    .Select(b => new ActiveBatchDto
                    {
                        Id = b.Id,
                        BatchNumber = b.BatchNumber,
                        TradeName = b.ExaminationBoardTrade.Trade.Name,
                        CurrentStudents = b.CurrentStudents ?? 0,
                        MaxStudents = b.MaxStudents ?? 0,
                        StartDate = b.StartDate ?? default,
                        EndDate = b.EndDate ?? default
                    })
                    .OrderBy(b => b.TradeName)
                    .ToListAsync()
            };

            return new ApiResponse<DashboardDto> { Success = true, Data = dashboardData, StatusCode = (int)HttpStatusCode.OK };
        }
    }
}
