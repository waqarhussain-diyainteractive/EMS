using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Faculty
{
    public class CreateAssignmentDto
    {
        [Required]
        public int TradeId { get; set; }
        public int? TradeBatchId { get; set; } // Optional: If null, it's a general assignment
    }
}
