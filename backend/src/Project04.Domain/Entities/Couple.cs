using Project04.Domain.Common;
using Project04.Domain.Enums;

namespace Project04.Domain.Entities;

public class Couple : BaseEntity
{
    public string InviteCode { get; set; } = string.Empty;

    public Guid CreatorId { get; set; }
    public User Creator { get; set; } = null!;

    public Guid? PartnerId { get; set; }
    public User? Partner { get; set; }

    public CoupleStatus Status { get; set; } = CoupleStatus.Waiting;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DissolvedAt { get; set; }

    public Pet? Pet { get; set; }
}
