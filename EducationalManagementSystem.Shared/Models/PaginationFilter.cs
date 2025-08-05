namespace EducationalManagementSystem.Shared.Models
{
    public class PaginationFilter
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
        public string? Status { get; set; }
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; } = false;
        public bool? IsActive { get; set; } // Filter by active status
        public bool IncludeDeleted { get; set; } = false; // Filter to include soft-deleted
    }
}
