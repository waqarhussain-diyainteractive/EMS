using EducationalManagementSystem.Domain.Entities.Base;

namespace EducationalManagementSystem.Domain.Entities
{
    public class Trade : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public virtual ICollection<TradeBatch> TradeBatches { get; set; } = new List<TradeBatch>();
        public virtual ICollection<FacultyTrade> FacultyTrades { get; set; } = new List<FacultyTrade>();
        public virtual ICollection<ExaminationBoardTrade> ExaminationBoardTrades { get; set; } = new List<ExaminationBoardTrade>();
        public virtual ICollection<TradeConsumable> TradeConsumables { get; set; } = new List<TradeConsumable>();
    }
}
