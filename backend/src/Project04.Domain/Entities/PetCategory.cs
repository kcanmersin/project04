using Project04.Domain.Common;

namespace Project04.Domain.Entities;

public class PetCategory : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    public ICollection<PetTemplate> Templates { get; set; } = new List<PetTemplate>();
}
