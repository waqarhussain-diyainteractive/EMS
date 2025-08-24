using EducationalManagementSystem.Domain.Entities;
using EducationalManagementSystem.Domain.Entities.Base;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Security.Claims;

namespace EducationalManagementSystem.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<User> Users { get; set; }
        public DbSet<StudentUser> StudentUsers { get; set; }
        public DbSet<StudentProfile> StudentProfiles { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Trade> Trades { get; set; }
        public DbSet<TradeBatch> TradeBatches { get; set; }
        public DbSet<StudentTrade> StudentTrades { get; set; }
        public DbSet<FacultyTrade> FacultyTrades { get; set; }
        public DbSet<ExaminationBoard> ExaminationBoards { get; set; }
        public DbSet<ExaminationBoardTrade> ExaminationBoardTrades { get; set; }
        public DbSet<FeeTransaction> FeeTransactions { get; set; }
        public DbSet<StudentFeedback> StudentFeedbacks { get; set; }
        public DbSet<Consumable> Consumables { get; set; }
        public DbSet<ConsumableUsage> ConsumableUsages { get; set; }
        public DbSet<Configuration> Configurations { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<StudentDocument> StudentDocuments { get; set; }
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
        public DbSet<FacultyAssignment> FacultyAssignments { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // 1. Seed all possible Permissions into the database
            var permissions = new List<Permission>
            {
                // Dashboard
                new Permission { Id = 1, Name = Shared.Constants.Permissions.Dashboard.View, Description = "Can view dashboard analytics", GroupName = "Dashboard" },
                // User Management
                new Permission { Id = 2, Name = Shared.Constants.Permissions.Users.View, Description = "Can view staff users", GroupName = "User Management" },
                new Permission { Id = 3, Name = Shared.Constants.Permissions.Users.Create, Description = "Can create staff users", GroupName = "User Management" },
                new Permission { Id = 4, Name = Shared.Constants.Permissions.Users.Edit, Description = "Can edit staff users", GroupName = "User Management" },
                new Permission { Id = 5, Name = Shared.Constants.Permissions.Users.Delete, Description = "Can delete staff users", GroupName = "User Management" },
                // Role Management
                new Permission { Id = 6, Name = Shared.Constants.Permissions.Roles.View, Description = "Can view roles", GroupName = "Role Management" },
                new Permission { Id = 7, Name = Shared.Constants.Permissions.Roles.Create, Description = "Can create roles", GroupName = "Role Management" },
                new Permission { Id = 8, Name = Shared.Constants.Permissions.Roles.Edit, Description = "Can edit roles", GroupName = "Role Management" },
                new Permission { Id = 9, Name = Shared.Constants.Permissions.Roles.Delete, Description = "Can delete roles", GroupName = "Role Management" },
                new Permission { Id = 10, Name = Shared.Constants.Permissions.PermissionsManagement.Manage, Description = "Can manage role permissions", GroupName = "Role Management" },
                // Faculty Management
                new Permission { Id = 11, Name = Shared.Constants.Permissions.Faculty.View, Description = "Can view faculty", GroupName = "Faculty Management" },
                new Permission { Id = 12, Name = Shared.Constants.Permissions.Faculty.Create, Description = "Can create faculty", GroupName = "Faculty Management" },
                new Permission { Id = 13, Name = Shared.Constants.Permissions.Faculty.Edit, Description = "Can edit faculty", GroupName = "Faculty Management" },
                new Permission { Id = 14, Name = Shared.Constants.Permissions.Faculty.Delete, Description = "Can delete faculty", GroupName = "Faculty Management" },
                new Permission { Id = 15, Name = Shared.Constants.Permissions.Faculty.ManageAssignments, Description = "Can manage faculty assignments", GroupName = "Faculty Management" },
                // Student Management
                new Permission { Id = 16, Name = Shared.Constants.Permissions.Students.View, Description = "Can view students", GroupName = "Student Management" },
                new Permission { Id = 17, Name = Shared.Constants.Permissions.Students.Create, Description = "Can create students", GroupName = "Student Management" },
                new Permission { Id = 18, Name = Shared.Constants.Permissions.Students.Edit, Description = "Can edit students", GroupName = "Student Management" },
                new Permission { Id = 19, Name = Shared.Constants.Permissions.Students.Delete, Description = "Can delete students", GroupName = "Student Management" },
                new Permission { Id = 20, Name = Shared.Constants.Permissions.Students.BulkUpload, Description = "Can bulk upload students", GroupName = "Student Management" },
                new Permission { Id = 21, Name = Shared.Constants.Permissions.Students.ManageEnrollments, Description = "Can manage student enrollments", GroupName = "Student Management" },
                // Academic Setup
                new Permission { Id = 22, Name = Shared.Constants.Permissions.Boards.View, Description = "Can view boards", GroupName = "Academic Setup" },
                new Permission { Id = 23, Name = Shared.Constants.Permissions.Boards.Create, Description = "Can create boards", GroupName = "Academic Setup" },
                new Permission { Id = 24, Name = Shared.Constants.Permissions.Boards.Edit, Description = "Can edit boards", GroupName = "Academic Setup" },
                new Permission { Id = 25, Name = Shared.Constants.Permissions.Boards.Delete, Description = "Can delete boards", GroupName = "Academic Setup" },
                new Permission { Id = 26, Name = Shared.Constants.Permissions.Boards.AssignTradeToBoard, Description = "Can assign trade to board", GroupName = "Academic Setup" },
                new Permission { Id = 27, Name = Shared.Constants.Permissions.Boards.BoardTradeList, Description = "Can show board trade list", GroupName = "Academic Setup" },

                new Permission { Id = 28, Name = Shared.Constants.Permissions.Trades.View, Description = "Can view trades", GroupName = "Academic Setup" },
                new Permission { Id = 29, Name = Shared.Constants.Permissions.Trades.Create, Description = "Can create trades", GroupName = "Academic Setup" },
                new Permission { Id = 30, Name = Shared.Constants.Permissions.Trades.Edit, Description = "Can edit trades", GroupName = "Academic Setup" },
                new Permission { Id = 31, Name = Shared.Constants.Permissions.Trades.Delete, Description = "Can delete trades", GroupName = "Academic Setup" },
                new Permission { Id = 32, Name = Shared.Constants.Permissions.Batches.View, Description = "Can view batches", GroupName = "Academic Setup" },
                new Permission { Id = 33, Name = Shared.Constants.Permissions.Batches.Create, Description = "Can create batches", GroupName = "Academic Setup" },
                new Permission { Id = 34, Name = Shared.Constants.Permissions.Batches.Edit, Description = "Can edit batches", GroupName = "Academic Setup" },
                new Permission { Id = 35, Name = Shared.Constants.Permissions.Batches.Delete, Description = "Can delete batches", GroupName = "Academic Setup" },
                // Inventory
                new Permission { Id = 36, Name = Shared.Constants.Permissions.Inventory.View, Description = "Can view inventory", GroupName = "Inventory" },
                new Permission { Id = 37, Name = Shared.Constants.Permissions.Inventory.Create, Description = "Can create inventory items", GroupName = "Inventory" },
                new Permission { Id = 38, Name = Shared.Constants.Permissions.Inventory.Edit, Description = "Can edit inventory items", GroupName = "Inventory" },
                new Permission { Id = 39, Name = Shared.Constants.Permissions.Inventory.Delete, Description = "Can delete inventory items", GroupName = "Inventory" },
                new Permission { Id = 40, Name = Shared.Constants.Permissions.Inventory.AddStock, Description = "Can add stock to inventory", GroupName = "Inventory" },
                new Permission { Id = 41, Name = Shared.Constants.Permissions.Inventory.RecordUsage, Description = "Can record consumable usage", GroupName = "Inventory" },
                // Reports
                new Permission { Id = 42, Name = Shared.Constants.Permissions.Reports.ViewUsage, Description = "Can view usage reports", GroupName = "Reports" },
                new Permission { Id = 43, Name = Shared.Constants.Permissions.Reports.ViewAttendance, Description = "Can view attendance reports", GroupName = "Reports" },
                // Fees
                new Permission { Id = 44, Name = Shared.Constants.Permissions.Fees.View, Description = "Can view fee transactions", GroupName = "Fees" },
                new Permission { Id = 45, Name = Shared.Constants.Permissions.Fees.RecordPayment, Description = "Can record payments", GroupName = "Fees" },
                new Permission { Id = 46, Name = Shared.Constants.Permissions.Fees.Edit, Description = "Can edit fee transactions", GroupName = "Fees" },
                new Permission { Id = 47, Name = Shared.Constants.Permissions.Fees.Delete, Description = "Can delete fee transactions", GroupName = "Fees" },
                // Feedback
                new Permission { Id = 48, Name = Shared.Constants.Permissions.Feedback.View, Description = "Can view student feedback", GroupName = "Feedback" },
                // Attendance (for Faculty)
                new Permission { Id = 49, Name = Shared.Constants.Permissions.Attendance.Mark, Description = "Can mark attendance", GroupName = "Attendance" }
            };
            modelBuilder.Entity<Permission>().HasData(permissions);

            // 3. Assign ALL permissions to the SuperAdmin role
            var rolePermissions = permissions.Select(permission => new RolePermission
            {
                RoleId = 1,
                PermissionId = permission.Id
            }).ToList();

            for (int i = 0; i < rolePermissions.Count; i++)
            {
                rolePermissions[i].Id = i + 1;
            }

            modelBuilder.Entity<RolePermission>().HasData(rolePermissions);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var method = typeof(ApplicationDbContext)
                        .GetMethod(nameof(SetSoftDeleteQueryFilter), BindingFlags.NonPublic | BindingFlags.Static);
                    if (method != null)
                    {
                        var genericMethod = method.MakeGenericMethod(entityType.ClrType);
                        genericMethod.Invoke(null, new object[] { modelBuilder });
                    }
                }
            }
        }

        private static void SetSoftDeleteQueryFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : BaseEntity
        {
            modelBuilder.Entity<TEntity>().HasQueryFilter(x => !x.IsDeleted);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker
                .Entries<BaseEntity>()
                .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted);

            var (userId, userType) = GetCurrentUserDetails();

            foreach (var entry in entries)
            {
                // --- FIX: Changed "Users" to "User" to match the JWT claim ---
                var auditUserId = userType == "User" ? userId : 1;

                if (entry.State == EntityState.Deleted)
                {
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAt = DateTime.UtcNow;
                    entry.Entity.DeletedBy = auditUserId;
                }
                else
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    entry.Entity.UpdatedBy = auditUserId;

                    if (entry.State == EntityState.Added)
                    {
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                        entry.Entity.CreatedBy = auditUserId;
                    }
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }

        private (int, string) GetCurrentUserDetails()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext?.User?.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var userTypeClaim = httpContext.User.FindFirst("userType")?.Value;

                if (int.TryParse(userIdClaim, out var userId) && !string.IsNullOrEmpty(userTypeClaim))
                {
                    return (userId, userTypeClaim);
                }
            }
            return (1, "User");
        }
    }
}