namespace EducationalManagementSystem.Shared.DTOs.Common
{
    public class BulkUploadResponseDto
    {
        public int TotalRecords { get; set; }
        public int SuccessfulImports { get; set; }
        public int FailedImports { get; set; }
        public List<FailedRecordDto> FailedRecords { get; set; } = new();
    }
}
