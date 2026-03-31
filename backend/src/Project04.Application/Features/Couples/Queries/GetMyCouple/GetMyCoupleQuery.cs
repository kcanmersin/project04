using MediatR;
using Microsoft.EntityFrameworkCore;
using Project04.Application.Common;
using Project04.Application.Common.Interfaces;
using Project04.Application.Features.Couples.DTOs;
using Project04.Domain.Entities;
using Project04.Domain.Enums;
using Project04.Domain.Interfaces;

namespace Project04.Application.Features.Couples.Queries.GetMyCouple;

public record GetMyCoupleQuery : IRequest<Result<CoupleDto?>>;

public class GetMyCoupleQueryHandler : IRequestHandler<GetMyCoupleQuery, Result<CoupleDto?>>
{
    private readonly IGenericRepository<Couple> _coupleRepo;
    private readonly ICurrentUserService _currentUser;

    public GetMyCoupleQueryHandler(IGenericRepository<Couple> coupleRepo, ICurrentUserService currentUser)
    {
        _coupleRepo = coupleRepo;
        _currentUser = currentUser;
    }

    public async Task<Result<CoupleDto?>> Handle(GetMyCoupleQuery request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId == null)
            return Result<CoupleDto?>.Unauthorized();

        var userId = _currentUser.UserId.Value;

        var couple = await _coupleRepo.Query()
            .Include(c => c.Creator)
            .Include(c => c.Partner)
            .FirstOrDefaultAsync(c =>
                (c.CreatorId == userId || c.PartnerId == userId)
                && c.Status != CoupleStatus.Dissolved, cancellationToken);

        if (couple == null)
            return Result<CoupleDto?>.Success(null);

        var dto = new CoupleDto(
            couple.Id,
            couple.InviteCode,
            couple.Status.ToString(),
            new CoupleUserDto(couple.Creator.Id, couple.Creator.FullName ?? "", couple.Creator.Email ?? ""),
            couple.Partner != null
                ? new CoupleUserDto(couple.Partner.Id, couple.Partner.FullName ?? "", couple.Partner.Email ?? "")
                : null,
            couple.CreatedAt);

        return Result<CoupleDto?>.Success(dto);
    }
}
