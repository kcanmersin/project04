using MediatR;
using Microsoft.EntityFrameworkCore;
using Project04.Application.Common;
using Project04.Application.Features.Pets.DTOs;
using Project04.Domain.Interfaces;
using Project04.Domain.Entities;

namespace Project04.Application.Features.Pets.Queries.GetPetCategories;

public record GetPetCategoriesQuery : IRequest<Result<List<PetCategoryDto>>>;

public class GetPetCategoriesQueryHandler : IRequestHandler<GetPetCategoriesQuery, Result<List<PetCategoryDto>>>
{
    private readonly IGenericRepository<PetCategory> _categoryRepo;

    public GetPetCategoriesQueryHandler(IGenericRepository<PetCategory> categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    public async Task<Result<List<PetCategoryDto>>> Handle(GetPetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await _categoryRepo.Query()
            .Include(c => c.Templates)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync(cancellationToken);

        var dtos = categories.Select(c => new PetCategoryDto(
            c.Id,
            c.Name,
            c.Icon,
            c.DisplayOrder,
            c.Templates.Select(t => new PetTemplateDto(
                t.Id,
                t.Name,
                t.ImageUrl,
                t.Description
            )).ToList()
        )).ToList();

        return Result<List<PetCategoryDto>>.Success(dtos);
    }
}
