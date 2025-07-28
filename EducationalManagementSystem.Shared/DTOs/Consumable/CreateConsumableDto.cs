using EducationalManagementSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Consumable
{
    public class CreateConsumableDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Required]
        public string Unit { get; set; } = string.Empty; // e.g., "pcs", "kg", "liters"
        [Required]
        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }
        [Required]
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }
        [Required]
        [Range(0, int.MaxValue)]
        public int MinimumStockLevel { get; set; }
        [Required]
        public ConsumableSource Source { get; set; }
    }
}
