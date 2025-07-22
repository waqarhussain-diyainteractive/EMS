using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class ExaminationBoardConfiguration : IEntityTypeConfiguration<ExaminationBoard>
    {
        public void Configure(EntityTypeBuilder<ExaminationBoard> builder)
        {
            builder.HasKey(eb => eb.Id);

            builder.Property(eb => eb.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(eb => eb.Description)
                .HasMaxLength(500);

            builder.Property(eb => eb.ContactEmail)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(eb => eb.ContactPhone)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(eb => eb.Address)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasIndex(eb => eb.Name)
                .IsUnique();

            // Relationships
            builder.HasMany(eb => eb.ExaminationBoardTrades)
                .WithOne(ebt => ebt.ExaminationBoard)
                .HasForeignKey(ebt => ebt.ExaminationBoardId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}