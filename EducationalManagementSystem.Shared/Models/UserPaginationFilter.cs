namespace EducationalManagementSystem.Shared.Models
{
    public class UserPaginationFilter : PaginationFilter
    {
        public bool? IsActive { get; set; } // Filter by active status
        public bool IncludeDeleted { get; set; } = false; // Filter to include soft-deleted
    }
}
