using EducationalManagementSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Fee
{
    public class UpdateFeeTransactionDto
    {
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? DiscountAmount { get; set; }

        [Required]
        public string PaymentMethod { get; set; } = string.Empty;
        public string? TransactionReference { get; set; }
        public string? Remarks { get; set; }
        public PaymentStatus Status { get; set; }
    }
}
