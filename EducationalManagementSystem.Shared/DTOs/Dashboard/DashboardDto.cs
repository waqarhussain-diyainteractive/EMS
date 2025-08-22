using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Shared.DTOs.Dashboard
{
    public class DashboardDto
    {
        public int TotalStudents { get; set; }
        public int TotalStaffUsers { get; set; }
        public int ActiveTrades { get; set; }
        public int TotalBoards { get; set; }
        public int TotalConsumables { get; set; }
        public int TotalFeedbacks { get; set; }
        public decimal CurrentMonthFeeCollection { get; set; }
        public int ActiveBatchesCount { get; set; }
        public int UpcomingBatchesCount { get; set; }
        public double AttendanceTodayPercentage { get; set; }
        public List<BatchDetailDto> Batches { get; set; } = new List<BatchDetailDto>();
    }

    public class BatchDetailDto
    {
        public int Id { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
        public string TradeName { get; set; } = string.Empty;
        public int CurrentStudents { get; set; }
        public int MaxStudents { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public BatchStatus Status { get; set; }
    }
}
