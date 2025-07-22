using EducationalManagementSystem.Domain.Entities.Base;
using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Domain.Entities
{
    public class Consumable : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int StockQuantity { get; set; }
        public int MinimumStockLevel { get; set; }
        public ConsumableSource Source { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public virtual ICollection<TradeConsumable> TradeConsumables { get; set; } = new List<TradeConsumable>();
        public virtual ICollection<ConsumableUsage> ConsumableUsages { get; set; } = new List<ConsumableUsage>();
    }
}
