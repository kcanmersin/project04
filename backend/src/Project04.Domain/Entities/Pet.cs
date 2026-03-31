using Project04.Domain.Common;

namespace Project04.Domain.Entities;

public class Pet : BaseEntity
{
    public Guid CoupleId { get; set; }
    public Couple Couple { get; set; } = null!;

    public Guid TemplateId { get; set; }
    public PetTemplate Template { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public int Hunger { get; set; } = 100;
    public int Happiness { get; set; } = 100;
    public int Cleanliness { get; set; } = 100;
    public int Health { get; set; } = 100;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastFedAt { get; set; }
    public DateTime? LastCleanedAt { get; set; }
    public DateTime? LastPlayedAt { get; set; }

    public ICollection<PetAction> Actions { get; set; } = new List<PetAction>();
}
