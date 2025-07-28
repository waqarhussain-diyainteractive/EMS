using EducationalManagementSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace EducationalManagementSystem.Shared.DTOs.Fee
{
    public class RecordPaymentDto
    {
        [Required]
        public int StudentProfileId { get; set; }

        [Required]
        public FeeType FeeType { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal Amount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? DiscountAmount { get; set; }

        [Required]
        public string PaymentMethod { get; set; } = string.Empty;

        public string? TransactionReference { get; set; }
        public string? Remarks { get; set; }
    }
}
