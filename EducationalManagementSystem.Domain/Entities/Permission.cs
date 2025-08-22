using EducationalManagementSystem.Domain.Entities.Base;

namespace EducationalManagementSystem.Domain.Entities
{
    public class Permission : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string GroupName { get; set; } = "General";
    }
}
