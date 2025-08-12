using EducationalManagementSystem.Domain.Entities.Base;

namespace EducationalManagementSystem.Domain.Entities
{
    public class StudentDocument : BaseEntity
    {
        public int StudentProfileId { get; set; }
        public string? DocumentType { get; set; }
        public string? FilePath { get; set; }

        public virtual StudentProfile StudentProfile { get; set; } = null!;
    }
}
