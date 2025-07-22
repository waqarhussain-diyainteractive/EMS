using EducationalManagementSystem.Domain.Entities.Base;

namespace EducationalManagementSystem.Domain.Entities
{
    public class ExaminationBoardTrade : BaseEntity
    {
        public int ExaminationBoardId { get; set; }
        public int TradeId { get; set; }
        public int DurationInMonths { get; set; }
        public decimal Fee { get; set; }
        public bool IsFree { get; set; } = false;
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public virtual ExaminationBoard ExaminationBoard { get; set; } = null!;
        public virtual Trade Trade { get; set; } = null!;
    }
}
