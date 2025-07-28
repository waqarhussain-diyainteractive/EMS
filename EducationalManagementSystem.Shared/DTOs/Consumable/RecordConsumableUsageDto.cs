using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Consumable
{
    public class RecordConsumableUsageDto
    {
        [Required]
        public int ConsumableId { get; set; }

        [Required]
        public int TradeBatchId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int QuantityUsed { get; set; }

        public string? Purpose { get; set; }
        public string? Remarks { get; set; }
    }
}
