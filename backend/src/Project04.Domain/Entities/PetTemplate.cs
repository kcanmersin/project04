using Project04.Domain.Common;

namespace Project04.Domain.Entities;

public class PetTemplate : BaseEntity
{
    public Guid CategoryId { get; set; }
    public PetCategory Category { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? Description { get; set; }
    public int BaseHungerRate { get; set; } = 5;
    public int BaseHappinessRate { get; set; } = 5;

    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
}
