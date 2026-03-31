using MediatR;
using Microsoft.EntityFrameworkCore;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;
using Project04.Application.Features.Pets.DTOs;
using Project04.Domain.Entities;
using Project04.Domain.Enums;
using Project04.Domain.Interfaces;

namespace Project04.Application.Features.Pets.Commands.PetInteraction;

public record FeedPetCommand : IRequest<Result<PetDto>>;
public record PlayWithPetCommand : IRequest<Result<PetDto>>;
public record CleanPetCommand : IRequest<Result<PetDto>>;

public class FeedPetCommandHandler : PetInteractionHandlerBase, IRequestHandler<FeedPetCommand, Result<PetDto>>
{
    public FeedPetCommandHandler(IGenericRepository<Couple> coupleRepo, IGenericRepository<PetAction> actionRepo,
        ICurrentUserService currentUser, IUnitOfWork unitOfWork) : base(coupleRepo, actionRepo, currentUser, unitOfWork) { }

    public Task<Result<PetDto>> Handle(FeedPetCommand request, CancellationToken ct)
        => HandleInteraction(PetActionType.Feed, ct);
}

public class PlayWithPetCommandHandler : PetInteractionHandlerBase, IRequestHandler<PlayWithPetCommand, Result<PetDto>>
{
    public PlayWithPetCommandHandler(IGenericRepository<Couple> coupleRepo, IGenericRepository<PetAction> actionRepo,
        ICurrentUserService currentUser, IUnitOfWork unitOfWork) : base(coupleRepo, actionRepo, currentUser, unitOfWork) { }

    public Task<Result<PetDto>> Handle(PlayWithPetCommand request, CancellationToken ct)
        => HandleInteraction(PetActionType.Play, ct);
}

public class CleanPetCommandHandler : PetInteractionHandlerBase, IRequestHandler<CleanPetCommand, Result<PetDto>>
{
    public CleanPetCommandHandler(IGenericRepository<Couple> coupleRepo, IGenericRepository<PetAction> actionRepo,
        ICurrentUserService currentUser, IUnitOfWork unitOfWork) : base(coupleRepo, actionRepo, currentUser, unitOfWork) { }

    public Task<Result<PetDto>> Handle(CleanPetCommand request, CancellationToken ct)
        => HandleInteraction(PetActionType.Clean, ct);
}

public abstract class PetInteractionHandlerBase
{
    private readonly IGenericRepository<Couple> _coupleRepo;
    private readonly IGenericRepository<PetAction> _actionRepo;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    protected PetInteractionHandlerBase(
        IGenericRepository<Couple> coupleRepo,
        IGenericRepository<PetAction> actionRepo,
        ICurrentUserService currentUser,
        IUnitOfWork unitOfWork)
    {
        _coupleRepo = coupleRepo;
        _actionRepo = actionRepo;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    protected async Task<Result<PetDto>> HandleInteraction(PetActionType actionType, CancellationToken ct)
    {
        if (_currentUser.UserId == null)
            return Result<PetDto>.Unauthorized();

        var userId = _currentUser.UserId.Value;

        var couple = await _coupleRepo.Query()
            .Include(c => c.Pet)
                .ThenInclude(p => p!.Template)
                    .ThenInclude(t => t.Category)
            .FirstOrDefaultAsync(c =>
                (c.CreatorId == userId || c.PartnerId == userId)
                && c.Status != CoupleStatus.Dissolved, ct);

        if (couple?.Pet == null)
            return Result<PetDto>.NotFound("Hayvaniniz bulunamadi.");

        var pet = couple.Pet;
        var now = DateTime.UtcNow;
        int change = Random.Shared.Next(8, 16);

        switch (actionType)
        {
            case PetActionType.Feed:
                pet.Hunger = Math.Min(100, pet.Hunger + change);
                pet.LastFedAt = now;
                break;
            case PetActionType.Play:
                pet.Happiness = Math.Min(100, pet.Happiness + change);
                pet.LastPlayedAt = now;
                break;
            case PetActionType.Clean:
                pet.Cleanliness = Math.Min(100, pet.Cleanliness + change);
                pet.LastCleanedAt = now;
                break;
        }

        // Saglik = ortalama
        pet.Health = (pet.Hunger + pet.Happiness + pet.Cleanliness) / 3;

        var action = new PetAction
        {
            PetId = pet.Id,
            UserId = userId,
            ActionType = actionType,
            StatChange = change
        };

        await _actionRepo.AddAsync(action, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        var dto = new PetDto(
            pet.Id, pet.Name,
            pet.Hunger, pet.Happiness, pet.Cleanliness, pet.Health,
            pet.Template.Name, pet.Template.ImageUrl,
            pet.Template.Category.Name, pet.Template.Category.Icon,
            pet.CreatedAt, pet.LastFedAt, pet.LastCleanedAt, pet.LastPlayedAt,
            pet.Hunger < 30 || pet.Happiness < 30 || pet.Cleanliness < 30);

        return Result<PetDto>.Success(dto);
    }
}
