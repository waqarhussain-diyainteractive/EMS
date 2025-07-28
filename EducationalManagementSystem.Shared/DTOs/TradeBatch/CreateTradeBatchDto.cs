using EducationalManagementSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.TradeBatch
{
    public class CreateTradeBatchDto
    {
        [Required]
        public int ExaminationBoardTradeId { get; set; }
        [Required]
        public string BatchNumber { get; set; } = string.Empty;
        [Required]
        public Session Session { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        [Required]
        [Range(1, 200)]
        public int MaxStudents { get; set; }
        [Required]
        public BatchStatus Status { get; set; }
    }
}
