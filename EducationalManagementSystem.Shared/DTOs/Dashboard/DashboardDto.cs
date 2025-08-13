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
        public List<ActiveBatchDto> ActiveBatches { get; set; } = new List<ActiveBatchDto>();
    }

    public class ActiveBatchDto
    {
        public int Id { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
        public string TradeName { get; set; } = string.Empty;
        public int CurrentStudents { get; set; }
        public int MaxStudents { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
