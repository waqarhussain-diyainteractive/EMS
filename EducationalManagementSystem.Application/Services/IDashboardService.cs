using EducationalManagementSystem.Shared.DTOs.Dashboard;
using EducationalManagementSystem.Shared.Models;

namespace EducationalManagementSystem.Application.Services
{
    public interface IDashboardService
    {
        Task<ApiResponse<DashboardDto>> GetDashboardDataAsync();
    }
}
