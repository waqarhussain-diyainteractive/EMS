using EducationalManagementSystem.Domain.Entities.Base;
using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Domain.Entities
{
    public class TradeBatch : BaseEntity
    {
        public int ExaminationBoardTradeId { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
        public Session Session { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public int? MaxStudents { get; set; }
        public int? CurrentStudents { get; set; }
        public BatchStatus Status { get; set; } = BatchStatus.Upcoming;

        // Navigation Properties
        public virtual ExaminationBoardTrade ExaminationBoardTrade { get; set; } = null!;
        public virtual ICollection<StudentTrade> StudentTrades { get; set; } = new List<StudentTrade>();
    }
}
