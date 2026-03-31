using MediatR;
using Microsoft.EntityFrameworkCore;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;
using Project04.Domain.Entities;
using Project04.Domain.Enums;
using Project04.Domain.Interfaces;

namespace Project04.Application.Features.Pets.Queries.GetPetActions;

public record PetActionDto(
    Guid Id,
    Guid UserId,
    string UserName,
    string ActionType,
    int StatChange,
    DateTime CreatedAt
);

public record GetPetActionsQuery : IRequest<Result<List<PetActionDto>>>;

public class GetPetActionsQueryHandler : IRequestHandler<GetPetActionsQuery, Result<List<PetActionDto>>>
{
    private readonly IGenericRepository<Couple> _coupleRepo;
    private readonly IGenericRepository<PetAction> _actionRepo;
    private readonly ICurrentUserService _currentUser;

    public GetPetActionsQueryHandler(
        IGenericRepository<Couple> coupleRepo,
        IGenericRepository<PetAction> actionRepo,
        ICurrentUserService currentUser)
    {
        _coupleRepo = coupleRepo;
        _actionRepo = actionRepo;
        _currentUser = currentUser;
    }

    public async Task<Result<List<PetActionDto>>> Handle(GetPetActionsQuery request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId == null)
            return Result<List<PetActionDto>>.Unauthorized();

        var userId = _currentUser.UserId.Value;

        var couple = await _coupleRepo.Query()
            .Include(c => c.Pet)
            .FirstOrDefaultAsync(c =>
                (c.CreatorId == userId || c.PartnerId == userId)
                && c.Status != CoupleStatus.Dissolved, cancellationToken);

        if (couple?.Pet == null)
            return Result<List<PetActionDto>>.Success(new List<PetActionDto>());

        var actions = await _actionRepo.Query()
            .Include(a => a.User)
            .Where(a => a.PetId == couple.Pet.Id)
            .OrderByDescending(a => a.CreatedAt)
            .Take(20)
            .Select(a => new PetActionDto(
                a.Id,
                a.UserId,
                a.User.FullName ?? a.User.Email ?? "",
                a.ActionType.ToString(),
                a.StatChange,
                a.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result<List<PetActionDto>>.Success(actions);
    }
}
