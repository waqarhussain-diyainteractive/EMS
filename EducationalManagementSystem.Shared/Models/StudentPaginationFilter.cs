using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Shared.Models
{
    public class StudentPaginationFilter : PaginationFilter
    {
        public StudentStatus? Status { get; set; }
        public int? TradeId { get; set; }
        public int? BatchId { get; set; }
    }
}
