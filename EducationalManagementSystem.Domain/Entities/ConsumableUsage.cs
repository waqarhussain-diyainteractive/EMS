using EducationalManagementSystem.Domain.Entities.Base;

namespace EducationalManagementSystem.Domain.Entities
{
    public class ConsumableUsage : BaseEntity
    {
        public int ConsumableId { get; set; }
        public int FacultyId { get; set; }
        public int TradeId { get; set; }
        public int TradeBatchId { get; set; }
        public int QuantityUsed { get; set; }
        public DateTime UsageDate { get; set; }
        public string? Purpose { get; set; }
        public string? Remarks { get; set; }

        // Navigation Properties
        public virtual Consumable Consumable { get; set; } = null!;
        public virtual Faculty Faculty { get; set; } = null!;
        public virtual Trade Trade { get; set; } = null!;
        public virtual TradeBatch TradeBatch { get; set; } = null!;
    }
}
