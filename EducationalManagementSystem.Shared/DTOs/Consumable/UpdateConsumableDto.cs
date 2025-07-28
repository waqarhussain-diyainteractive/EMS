using EducationalManagementSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Consumable
{
    public class UpdateConsumableDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Required]
        public string Unit { get; set; } = string.Empty;
        [Required]
        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }
        [Required]
        [Range(0, int.MaxValue)]
        public int MinimumStockLevel { get; set; }
        [Required]
        public ConsumableSource Source { get; set; }
        [Required]
        public bool IsActive { get; set; }
    }
}
