namespace EducationalManagementSystem.Shared.DTOs.Consumable
{
    public class ConsumableUsageDto
    {
        public int Id { get; set; }
        public string ConsumableName { get; set; } = string.Empty;
        public string FacultyName { get; set; } = string.Empty;
        public string TradeName { get; set; } = string.Empty;
        public string BatchNumber { get; set; } = string.Empty;
        public int QuantityUsed { get; set; }
        public DateTime UsageDate { get; set; }
        public string? Purpose { get; set; }
        public string? Remarks { get; set; }
    }
}
