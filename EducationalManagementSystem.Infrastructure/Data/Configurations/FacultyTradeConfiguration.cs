using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EducationalManagementSystem.Domain.Entities;

namespace EducationalManagementSystem.Infrastructure.Data.Configurations
{
    public class FacultyTradeConfiguration : IEntityTypeConfiguration<FacultyTrade>
    {
        public void Configure(EntityTypeBuilder<FacultyTrade> builder)
        {
            builder.HasKey(ft => ft.Id);

            builder.HasIndex(ft => new { ft.FacultyId, ft.TradeId })
                .IsUnique();
        }
    }
}