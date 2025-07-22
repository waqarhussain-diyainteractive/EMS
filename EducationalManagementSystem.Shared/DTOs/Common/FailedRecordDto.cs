namespace EducationalManagementSystem.Shared.DTOs.Common
{
    public class FailedRecordDto
    {
        public int RowNumber { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public object? RecordData { get; set; }
    }
}
