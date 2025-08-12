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

        public async Task<ApiResponse<DashboardStatsDto>> GetDashboardStatsAsync()
        {
            var stats = new DashboardStatsDto
            {
                ActiveStudents = await _context.StudentProfiles
                    .CountAsync(s => s.Status == StudentStatus.Active),

                ActiveFaculty = await _context.Faculties
                    .CountAsync(f => f.Status == FacultyStatus.Active),

                OngoingBatches = await _context.TradeBatches
                    .CountAsync(b => b.Status == BatchStatus.Active), // Assuming 'Active' is the enum for ongoing

                LowStockItems = await _context.Consumables
                    .CountAsync(c => c.StockQuantity <= c.MinimumStockLevel)
            };

            return new ApiResponse<DashboardStatsDto>
            {
                Success = true,
                Data = stats,
                StatusCode = (int)HttpStatusCode.OK
            };
        }
    }
}
