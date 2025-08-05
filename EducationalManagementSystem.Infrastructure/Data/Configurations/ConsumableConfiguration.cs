using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class ConsumableConfiguration : IEntityTypeConfiguration<Consumable>
    {
        public void Configure(EntityTypeBuilder<Consumable> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(c => c.Description)
                .HasMaxLength(500);

            builder.Property(c => c.Unit)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.UnitPrice)
                .HasPrecision(18, 2); // FIX: Use HasPrecision instead of HasColumnType

            builder.HasIndex(c => c.Name)
                .IsUnique();

            builder.Property(f => f.Source)
                   .HasConversion<string>()
                   .HasMaxLength(50);

            // Relationships
            builder.HasMany(c => c.TradeConsumables)
                .WithOne(tc => tc.Consumable)
                .HasForeignKey(tc => tc.ConsumableId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.ConsumableUsages)
                .WithOne(cu => cu.Consumable)
                .HasForeignKey(cu => cu.ConsumableId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
