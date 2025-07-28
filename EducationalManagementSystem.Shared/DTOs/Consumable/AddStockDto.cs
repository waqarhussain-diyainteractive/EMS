using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Consumable
{
    public class AddStockDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int QuantityToAdd { get; set; }
    }
}
