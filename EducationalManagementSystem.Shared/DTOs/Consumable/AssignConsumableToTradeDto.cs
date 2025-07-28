using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Consumable
{
    public class AssignConsumableToTradeDto
    {
        [Required]
        public int ConsumableId { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int RequiredQuantity { get; set; }
    }
}
