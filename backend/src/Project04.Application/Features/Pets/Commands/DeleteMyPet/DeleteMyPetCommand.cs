using MediatR;
using Microsoft.EntityFrameworkCore;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;
using Project04.Domain.Entities;
using Project04.Domain.Enums;
using Project04.Domain.Interfaces;

namespace Project04.Application.Features.Pets.Commands.DeleteMyPet;

public record DeleteMyPetCommand : IRequest<Result<bool>>;

public class DeleteMyPetCommandHandler : IRequestHandler<DeleteMyPetCommand, Result<bool>>
{
    private readonly IGenericRepository<Pet> _petRepo;
    private readonly IGenericRepository<Couple> _coupleRepo;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteMyPetCommandHandler(
        IGenericRepository<Pet> petRepo,
        IGenericRepository<Couple> coupleRepo,
        ICurrentUserService currentUser,
        IUnitOfWork unitOfWork)
    {
        _petRepo = petRepo;
        _coupleRepo = coupleRepo;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(DeleteMyPetCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId == null)
            return Result<bool>.Unauthorized();

        var userId = _currentUser.UserId.Value;

        var couple = await _coupleRepo.Query()
            .Include(c => c.Pet)
            .FirstOrDefaultAsync(c =>
                (c.CreatorId == userId || c.PartnerId == userId)
                && c.Status != CoupleStatus.Dissolved, cancellationToken);

        if (couple?.Pet == null)
            return Result<bool>.NotFound("Hayvaniniz bulunamadi.");

        _petRepo.Delete(couple.Pet);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
