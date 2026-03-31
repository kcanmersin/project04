namespace Project04.Application.Features.Pets.DTOs;

public record PetCategoryDto(
    Guid Id,
    string Name,
    string Icon,
    int DisplayOrder,
    List<PetTemplateDto> Templates
);

public record PetTemplateDto(
    Guid Id,
    string Name,
    string? ImageUrl,
    string? Description
);

public record PetDto(
    Guid Id,
    string Name,
    int Hunger,
    int Happiness,
    int Cleanliness,
    int Health,
    string TemplateName,
    string? TemplateImageUrl,
    string CategoryName,
    string CategoryIcon,
    DateTime CreatedAt,
    DateTime? LastFedAt,
    DateTime? LastCleanedAt,
    DateTime? LastPlayedAt,
    bool NeedsAttention  // herhangi bir stat 30'un altindaysa true
);
