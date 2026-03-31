using Project04.Domain.Common;
using Project04.Domain.Enums;

namespace Project04.Domain.Entities;

public class PetAction : BaseEntity
{
    public Guid PetId { get; set; }
    public Pet Pet { get; set; } = null!;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public PetActionType ActionType { get; set; }
    public int StatChange { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
