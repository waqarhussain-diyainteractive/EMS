using EducationalManagementSystem.Domain.Entities.Base;

namespace EducationalManagementSystem.Domain.Entities
{
    public class TradeConsumable : BaseEntity
    {
        public int TradeId { get; set; }
        public int ConsumableId { get; set; }
        public int? RequiredQuantity { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public virtual Trade Trade { get; set; } = null!;
        public virtual Consumable Consumable { get; set; } = null!;
    }
}
