using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Shared.Models
{
    public class FeeTransactionFilter : PaginationFilter
    {
        public int? TradeId { get; set; }
        public int? BatchId { get; set; }
        public PaymentStatus? Status { get; set; }
        public string? StudentStatus { get; set; }
    }
}
