using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Faculty
{
    public class AssignTradeDto
    {
        [Required]
        public int TradeId { get; set; }
    }
}
