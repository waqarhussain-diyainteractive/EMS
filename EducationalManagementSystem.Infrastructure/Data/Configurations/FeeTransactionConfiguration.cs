using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class FeeTransactionConfiguration : IEntityTypeConfiguration<FeeTransaction>
    {
        public void Configure(EntityTypeBuilder<FeeTransaction> builder)
        {
            builder.HasKey(ft => ft.Id);

            // FIX: Correct relationship to StudentProfile
            builder.HasOne(ft => ft.StudentProfile)
                .WithMany(p => p.FeeTransactions)
                .HasForeignKey(ft => ft.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(ft => ft.Amount).HasPrecision(18, 2);
            builder.Property(ft => ft.DiscountAmount).HasPrecision(18, 2);
            builder.Property(ft => ft.FinalAmount).HasPrecision(18, 2);
        }
    }
}