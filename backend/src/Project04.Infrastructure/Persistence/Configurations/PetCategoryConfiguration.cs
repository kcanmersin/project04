using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project04.Domain.Entities;

namespace Project04.Infrastructure.Persistence.Configurations;

public class PetCategoryConfiguration : IEntityTypeConfiguration<PetCategory>
{
    public void Configure(EntityTypeBuilder<PetCategory> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Icon).HasMaxLength(50);

        builder.HasMany(x => x.Templates)
            .WithOne(x => x.Category)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
