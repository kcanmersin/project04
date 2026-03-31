using MediatR;
using Microsoft.EntityFrameworkCore;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;
using Project04.Application.Features.Couples.DTOs;
using Project04.Domain.Entities;
using Project04.Domain.Enums;
using Project04.Domain.Interfaces;

namespace Project04.Application.Features.Couples.Commands.CreateCouple;

public record CreateCoupleCommand : IRequest<Result<CoupleDto>>;

public class CreateCoupleCommandHandler : IRequestHandler<CreateCoupleCommand, Result<CoupleDto>>
{
    private readonly IGenericRepository<Couple> _coupleRepo;
    private readonly ICurrentUserService _currentUser;
    private readonly IIdentityService _identityService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCoupleCommandHandler(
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

    public async Task<Result<CoupleDto>> Handle(CreateCoupleCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId == null)
            return Result<CoupleDto>.Unauthorized();

        var userId = _currentUser.UserId.Value;

        // Zaten bir ciftte mi?
        var existing = await _coupleRepo.Query()
            .FirstOrDefaultAsync(c =>
                (c.CreatorId == userId || c.PartnerId == userId)
                && c.Status != CoupleStatus.Dissolved, cancellationToken);

        if (existing != null)
            return Result<CoupleDto>.Failure("Zaten bir cifttesiniz.");

        // 6 haneli benzersiz kod uret
        string code;
        do
        {
            code = GenerateCode();
        } while (await _coupleRepo.Query().AnyAsync(c => c.InviteCode == code, cancellationToken));

        var couple = new Couple
        {
            CreatorId = userId,
            InviteCode = code,
            Status = CoupleStatus.Waiting
        };

        await _coupleRepo.AddAsync(couple, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var user = await _identityService.GetUserByIdAsync(userId);

        var dto = new CoupleDto(
            couple.Id,
            couple.InviteCode,
            couple.Status.ToString(),
            new CoupleUserDto(userId, user?.FullName ?? "", user?.Email ?? ""),
            null,
            couple.CreatedAt);

        return Result<CoupleDto>.Created(dto);
    }

    private static string GenerateCode()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var random = new Random();
        return new string(Enumerable.Range(0, 6).Select(_ => chars[random.Next(chars.Length)]).ToArray());
    }
}
