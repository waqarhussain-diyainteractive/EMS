using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.ExaminationBoard
{
    public class AssignTradeToBoardDto
    {
        [Required]
        public int TradeId { get; set; }
        [Required]
        public int DurationInMonths { get; set; }
        [Required]
        public decimal Fee { get; set; }
        public bool IsFree { get; set; } = false;
    }
}
