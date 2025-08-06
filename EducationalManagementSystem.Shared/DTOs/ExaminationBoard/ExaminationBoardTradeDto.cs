namespace EducationalManagementSystem.Shared.DTOs.ExaminationBoard
{
    public class ExaminationBoardTradeDto
    {
        public int Id { get; set; }
        public int ExaminationBoardId { get; set; }
        public int TradeId { get; set; }
        public int DurationInMonths { get; set; }
        public decimal Fee { get; set; }
        public bool IsFree { get; set; }
        public bool IsActive { get; set; }
    }
}
