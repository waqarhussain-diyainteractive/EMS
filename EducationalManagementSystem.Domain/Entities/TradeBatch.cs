using EducationalManagementSystem.Domain.Entities.Base;
using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Domain.Entities
{
    public class TradeBatch : BaseEntity
    {
        public int TradeId { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? MaxStudents { get; set; }
        public int? CurrentStudents { get; set; }
        public BatchStatus Status { get; set; } = BatchStatus.Active;

        // Navigation Properties
        public virtual Trade Trade { get; set; } = null!;
        public virtual ICollection<StudentTrade> StudentTrades { get; set; } = new List<StudentTrade>();
    }
}
