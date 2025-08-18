namespace EducationalManagementSystem.Shared.Models
{
    public class ConsumableUsageFilter : PaginationFilter
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? TradeId { get; set; }
        public int? BatchId { get; set; }
    }
}
