using EducationalManagementSystem.Domain.Entities.Base;
using EducationalManagementSystem.Domain.Enums;

namespace EducationalManagementSystem.Domain.Entities
{
    public class AttendanceRecord : BaseEntity
    {
        public int StudentProfileId { get; set; }
        public int TradeBatchId { get; set; }
        public int MarkedByFacultyId { get; set; }
        public DateOnly Date { get; set; }
        public AttendanceStatus Status { get; set; }
        public string? Remarks { get; set; }

        public virtual StudentProfile StudentProfile { get; set; } = null!;
        public virtual TradeBatch TradeBatch { get; set; } = null!;
        public virtual Faculty MarkedByFaculty { get; set; } = null!;
    }
}
