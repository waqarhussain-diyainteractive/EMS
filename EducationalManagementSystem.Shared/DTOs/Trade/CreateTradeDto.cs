using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Trade
{
    public class CreateTradeDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }
    }
}
