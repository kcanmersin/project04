using MediatR;
using Microsoft.EntityFrameworkCore;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;
using Project04.Application.Features.Pets.DTOs;
using Project04.Domain.Entities;
using Project04.Domain.Enums;
using Project04.Domain.Interfaces;

namespace Project04.Application.Features.Pets.Queries.GetMyPet;

public record GetMyPetQuery : IRequest<Result<PetDto?>>;

public class GetMyPetQueryHandler : IRequestHandler<GetMyPetQuery, Result<PetDto?>>
{
    private readonly IGenericRepository<Couple> _coupleRepo;
    private readonly ICurrentUserService _currentUser;

    public GetMyPetQueryHandler(IGenericRepository<Couple> coupleRepo, ICurrentUserService currentUser)
    {
        _coupleRepo = coupleRepo;
        _currentUser = currentUser;
    }

    public async Task<Result<PetDto?>> Handle(GetMyPetQuery request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId == null)
            return Result<PetDto?>.Unauthorized();

        var userId = _currentUser.UserId.Value;

        var couple = await _coupleRepo.Query()
            .Include(c => c.Pet)
                .ThenInclude(p => p!.Template)
                    .ThenInclude(t => t.Category)
            .FirstOrDefaultAsync(c =>
                (c.CreatorId == userId || c.PartnerId == userId)
                && c.Status != CoupleStatus.Dissolved, cancellationToken);

        if (couple?.Pet == null)
            return Result<PetDto?>.Success(null);

        var pet = couple.Pet;
        var dto = new PetDto(
            pet.Id, pet.Name,
            pet.Hunger, pet.Happiness, pet.Cleanliness, pet.Health,
            pet.Template.Name, pet.Template.ImageUrl,
            pet.Template.Category.Name, pet.Template.Category.Icon,
            pet.CreatedAt, pet.LastFedAt, pet.LastCleanedAt, pet.LastPlayedAt,
            pet.Hunger < 30 || pet.Happiness < 30 || pet.Cleanliness < 30);

        return Result<PetDto?>.Success(dto);
    }
}
