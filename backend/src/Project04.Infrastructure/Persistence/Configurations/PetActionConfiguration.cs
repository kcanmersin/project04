using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project04.Domain.Entities;

namespace Project04.Infrastructure.Persistence.Configurations;

public class PetActionConfiguration : IEntityTypeConfiguration<PetAction>
{
    public void Configure(EntityTypeBuilder<PetAction> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Pet)
            .WithMany(p => p.Actions)
            .HasForeignKey(x => x.PetId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.PetId, x.CreatedAt });
    }
}
