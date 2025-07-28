using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Shared.DTOs.Fee
{
    public class FeeTransactionDto
    {
        public int Id { get; set; }
        public int StudentProfileId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public FeeType FeeType { get; set; }
        public decimal Amount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string? TransactionReference { get; set; }
        public PaymentStatus Status { get; set; }
        public string? Remarks { get; set; }
    }
}
