using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;
using Project04.Application.Features.Couples.DTOs;
using Project04.Domain.Entities;
using Project04.Domain.Enums;
using Project04.Domain.Interfaces;

namespace Project04.Application.Features.Couples.Commands.JoinCouple;

public record JoinCoupleCommand(string InviteCode) : IRequest<Result<CoupleDto>>;

public class JoinCoupleCommandValidator : AbstractValidator<JoinCoupleCommand>
{
    public JoinCoupleCommandValidator()
    {
        RuleFor(x => x.InviteCode).NotEmpty().Length(6);
    }
}

public class JoinCoupleCommandHandler : IRequestHandler<JoinCoupleCommand, Result<CoupleDto>>
{
    private readonly IGenericRepository<Couple> _coupleRepo;
    private readonly ICurrentUserService _currentUser;
    private readonly IIdentityService _identityService;
    private readonly IUnitOfWork _unitOfWork;

    public JoinCoupleCommandHandler(
        IGenericRepository<Couple> coupleRepo,
        ICurrentUserService currentUser,
        IIdentityService identityService,
        IUnitOfWork unitOfWork)
    {
        _coupleRepo = coupleRepo;
        _currentUser = currentUser;
        _identityService = identityService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<CoupleDto>> Handle(JoinCoupleCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId == null)
            return Result<CoupleDto>.Unauthorized();

        var userId = _currentUser.UserId.Value;

        // Zaten bir ciftte mi?
        var existingCouple = await _coupleRepo.Query()
            .FirstOrDefaultAsync(c =>
                (c.CreatorId == userId || c.PartnerId == userId)
                && c.Status != CoupleStatus.Dissolved, cancellationToken);

        if (existingCouple != null)
            return Result<CoupleDto>.Failure("Zaten bir cifttesiniz. Onca ayrilmaniz gerekir.");

        var couple = await _coupleRepo.Query()
            .Include(c => c.Creator)
            .FirstOrDefaultAsync(c =>
                c.InviteCode == request.InviteCode.ToUpper()
                && c.Status == CoupleStatus.Waiting, cancellationToken);

        if (couple == null)
            return Result<CoupleDto>.NotFound("Gecersiz veya kullanilmis davet kodu.");

        if (couple.CreatorId == userId)
            return Result<CoupleDto>.Failure("Kendi davet kodunuzu kullanamazsiniz.");

        couple.PartnerId = userId;
        couple.Status = CoupleStatus.Active;
        _coupleRepo.Update(couple);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var partner = await _identityService.GetUserByIdAsync(userId);

        var dto = new CoupleDto(
            couple.Id,
            couple.InviteCode,
            couple.Status.ToString(),
            new CoupleUserDto(couple.Creator.Id, couple.Creator.FullName ?? "", couple.Creator.Email ?? ""),
            new CoupleUserDto(userId, partner?.FullName ?? "", partner?.Email ?? ""),
            couple.CreatedAt);

        return Result<CoupleDto>.Success(dto);
    }
}
