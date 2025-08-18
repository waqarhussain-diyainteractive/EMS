using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Shared.DTOs.TradeBatch
{
    public class TradeBatchDto
    {
        public int Id { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
        public Session Session { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public int? MaxStudents { get; set; }
        public int? CurrentStudents { get; set; }
        public BatchStatus Status { get; set; }

        // Related Info for Frontend Display
        public int ExaminationBoardTradeId { get; set; }
        public string TradeName { get; set; } = string.Empty;
        public string BoardName { get; set; } = string.Empty;
        public int DurationInMonths { get; set; }
    }
}
