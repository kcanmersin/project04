using MediatR;
using Microsoft.EntityFrameworkCore;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;
using Project04.Domain.Entities;
using Project04.Domain.Enums;
using Project04.Domain.Interfaces;

namespace Project04.Application.Features.Couples.Commands.DissolveCouple;

public record DissolveCoupleCommand : IRequest<Result<bool>>;

public class DissolveCoupleCommandHandler : IRequestHandler<DissolveCoupleCommand, Result<bool>>
{
    private readonly IGenericRepository<Couple> _coupleRepo;
    private readonly ICurrentUserService _currentUser;
    private readonly IUnitOfWork _unitOfWork;

    public DissolveCoupleCommandHandler(
        IGenericRepository<Couple> coupleRepo,
        ICurrentUserService currentUser,
        IUnitOfWork unitOfWork)
    {
        _coupleRepo = coupleRepo;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(DissolveCoupleCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId == null)
            return Result<bool>.Unauthorized();

        var userId = _currentUser.UserId.Value;

        var couple = await _coupleRepo.Query()
            .FirstOrDefaultAsync(c =>
                (c.CreatorId == userId || c.PartnerId == userId)
                && c.Status != CoupleStatus.Dissolved, cancellationToken);

        if (couple == null)
            return Result<bool>.NotFound("Ciftiniz bulunamadi.");

        // Partner ayriliyor → couple waiting'e doner, pet kurucuda kalir
        if (couple.PartnerId == userId)
        {
            couple.PartnerId = null;
            couple.Status = CoupleStatus.Waiting;
        }
        else
        {
            // Kurucu ayriliyorsa ve partner varsa → partner yeni kurucu olur
            if (couple.PartnerId != null)
            {
                couple.CreatorId = couple.PartnerId.Value;
                couple.PartnerId = null;
                couple.Status = CoupleStatus.Waiting;
            }
            else
            {
                // Tek basina → tamamen boz
                couple.Status = CoupleStatus.Dissolved;
                couple.DissolvedAt = DateTime.UtcNow;
            }
        }

        _coupleRepo.Update(couple);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
