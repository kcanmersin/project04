using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project04.Domain.Entities;

namespace Project04.Infrastructure.Persistence.Configurations;

public class PetTemplateConfiguration : IEntityTypeConfiguration<PetTemplate>
{
    public void Configure(EntityTypeBuilder<PetTemplate> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.ImageUrl).HasMaxLength(500);
        builder.Property(x => x.Description).HasMaxLength(500);
    }
}
