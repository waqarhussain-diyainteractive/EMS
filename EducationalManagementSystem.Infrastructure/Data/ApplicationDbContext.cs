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