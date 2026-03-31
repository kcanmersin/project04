using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Project04.Domain.Entities;

namespace Project04.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<User, Role, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<PetCategory> PetCategories => Set<PetCategory>();
    public DbSet<PetTemplate> PetTemplates => Set<PetTemplate>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Couple> Couples => Set<Couple>();
    public DbSet<PetAction> PetActions => Set<PetAction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
